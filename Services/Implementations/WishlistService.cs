using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class WishlistService : IWishlistService
    {
        private readonly WebLegoContext _context;

        public WishlistService(WebLegoContext context)
        {
            _context = context;
        }

        private int GetUserId(ClaimsPrincipal user)
        {
            var userIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                throw new UnauthorizedAccessException("User is not authenticated properly.");
            }
            return userId;
        }

        public async Task<IEnumerable<WishlistProductDto>> GetWishlistAsync(ClaimsPrincipal user)
        {
            var userId = GetUserId(user);

            return await _context.SanPhamYeuThiches
                .Where(w => w.IdNd == userId)
                .Select(w => new WishlistProductDto
                {
                    Id = w.IdSp,
                    MaSP = w.IdSpNavigation.MaSp,
                    TenSP = w.IdSpNavigation.TenSp,
                    DonGia = w.IdSpNavigation.DonGia ?? 0,
                    HinhAnhChinh = w.IdSpNavigation.HinhAnhSp,
                    TenChuDe = w.IdSpNavigation.ChuDeNavigation.TenChuDe
                })
                .ToListAsync();
        }

        public async Task<bool> ToggleWishlistAsync(int productId, ClaimsPrincipal user)
        {
            var userId = GetUserId(user);

            var wishlistItem = await _context.SanPhamYeuThiches
                .FirstOrDefaultAsync(w => w.IdNd == userId && w.IdSp == productId);

            if (wishlistItem != null)
            {
                // Item exists, remove it
                _context.SanPhamYeuThiches.Remove(wishlistItem);
                await _context.SaveChangesAsync();
                return false; // Now it's not a favorite
            }
            else
            {
                // Item does not exist, add it
                var newWishlistItem = new SanPhamYeuThich
                {
                    IdNd = userId,
                    IdSp = productId,
                    NgayThem = DateTime.UtcNow
                };
                _context.SanPhamYeuThiches.Add(newWishlistItem);
                await _context.SaveChangesAsync();
                return true; // Now it's a favorite
            }
        }

        public async Task<IEnumerable<int>> GetWishlistIdsAsync(ClaimsPrincipal user)
        {
            var userId = GetUserId(user);

            return await _context.SanPhamYeuThiches
                .Where(w => w.IdNd == userId)
                .Select(w => w.IdSp)
                .ToListAsync();
        }
    }
}
