using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Pr4VVG_API.Services
{
    public class PickupPointService
    {
        private readonly Models.MarketplaceContext _context;

        public PickupPointService(Models.MarketplaceContext context) => _context = context;

        public async Task<List<DTOs.PickupPoint>> GetPickupPoints()
        {
            return await _context.PickupPoints
                .AsNoTracking()
                .Select(x => new DTOs.PickupPoint(x))
                .ToListAsync();
        }

        public async Task<DTOs.PickupPoint> CreatePickupPoint(string name, string address)
        {
            var pickupPoint = new Models.PickupPoint { Name = name, Address = address, IsActive = true };
            _context.PickupPoints.Add(pickupPoint);
            await _context.SaveChangesAsync();
            return new DTOs.PickupPoint(pickupPoint);
        }

        public async Task<bool> ModifyPickupPoint(int pickupPointId, string? name, string? address, bool? isActive)
        {
            var pickupPoint = await _context.PickupPoints.Where(x => x.Id == pickupPointId).FirstOrDefaultAsync();
            if (pickupPoint == null)
                return false;
            if (name != null)
                pickupPoint.Name = name;
            if (address != null)
                pickupPoint.Address = address;
            if (isActive.HasValue)
                pickupPoint.IsActive = isActive.Value;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
