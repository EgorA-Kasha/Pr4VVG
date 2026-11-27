using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Pr4VVG_API.Models;
using Pr4VVG_API.Mappings;
using DTOs = Pr4.Common.DTOs;

namespace Pr4VVG_API.Services;

public enum ReviewCreateError
{
    None,
    ProductNotFound,
    UserNotFound,
    AlreadyExists
}

public class ReviewService
{
    private readonly MarketplaceContext _context;

    public ReviewService(MarketplaceContext context) => _context = context;

    public async Task<(DTOs.Review? Review, ReviewCreateError Error)> CreateAsync(int userId, DTOs.ReviewNew request)
    {
        var review = new Review
        {
            UserId = userId,
            ProductId = request.Product,
            Rating = (byte)request.Rating,
            Comment = request.Comment
        };

        _context.Reviews.Add(review);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (UniqueConstraintException)
        {
            return (null, ReviewCreateError.AlreadyExists);
        }
        catch (ReferenceConstraintException ex)
        {
            if (ex.ConstraintName == "FK_Reviews_User" ||
                !await _context.Users.AnyAsync(u => u.Id == userId))
                return (null, ReviewCreateError.UserNotFound);

            return (null, ReviewCreateError.ProductNotFound);
        }

        var created = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
                .ThenInclude(u => u.Role)
            .FirstAsync(r => r.Id == review.Id);

        return (created.ToDto(), ReviewCreateError.None);
    }

    public async Task<bool> DeleteAsync(int reviewId)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
        if (review == null)
            return false;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return true;
    }
}
