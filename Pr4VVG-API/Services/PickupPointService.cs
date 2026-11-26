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

        public async Task<DTOs.PickupPoint?> ModifyPickupPoint(int pickupPointId, DTOs.PickupPointPatch patch)
        {
            var pickupPoint = await _context.PickupPoints.FirstOrDefaultAsync(x => x.Id == pickupPointId);
            if (pickupPoint == null)
                return null;
            if (patch.Name.IsSpecified)
                pickupPoint.Name = patch.Name.Value;
            if (patch.Address.IsSpecified)
                pickupPoint.Address = patch.Address.Value;
            if (patch.IsActive.IsSpecified)
                pickupPoint.IsActive = patch.IsActive.Value;
            await _context.SaveChangesAsync();
            return new DTOs.PickupPoint(pickupPoint);
        }
    }
}
