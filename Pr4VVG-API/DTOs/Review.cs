namespace Pr4VVG_API.DTOs;

public struct Review(Models.Review review)
{
    public int Id = review.Id;
    public User User = new(review.User);
    public int Rating = review.Rating;
    public string? Comment = review.Comment;
    public DateTime CreatedAt = review.CreatedAt;
}

public struct ReviewNew
{
    public int Product;
    public int Rating;
    public string? Comment;
}
