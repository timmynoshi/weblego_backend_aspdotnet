using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly WebLegoContext _context;

        public CartService(WebLegoContext context)
        {
            _context = context;
        }

        private async Task<GioHang> GetOrCreateCartAsync(ClaimsPrincipal user)
        {
            var userIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
            {
                throw new UnauthorizedAccessException("User is not authenticated properly.");
            }

            var cart = await _context.GioHangs
                .Include(g => g.ChiTietGioHangs)
                .ThenInclude(ct => ct.IdSpNavigation)
                .ThenInclude(sp => sp.ChuDeNavigation) // Eager load the theme information
                .FirstOrDefaultAsync(g => g.IdNd == userId);

            if (cart == null)
            {
                cart = new GioHang
                {
                    IdNd = userId,
                    NgayTao = DateTime.UtcNow
                };
                _context.GioHangs.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<CartDto> GetCartAsync(ClaimsPrincipal user)
        {
            var cart = await GetOrCreateCartAsync(user);

            var cartDto = new CartDto
            {
                Items = cart.ChiTietGioHangs.Select(ct => new CartItemDto
                {
                    ProductId = ct.IdSp,
                    ProductName = ct.IdSpNavigation.TenSp,
                    ProductImage = ct.IdSpNavigation.HinhAnhSp,
                    Price = ct.IdSpNavigation.DonGia ?? 0,
                    Quantity = ct.SoLuong ?? 0,
                    Total = ((ct.IdSpNavigation.DonGia ?? 0) * (ct.SoLuong ?? 0)),
                    ProductCode = ct.IdSpNavigation.MaSp,
                    ThemeName = ct.IdSpNavigation.ChuDeNavigation?.TenChuDe
                }).ToList(),
            };

            cartDto.GrandTotal = cartDto.Items.Sum(item => item.Total);

            return cartDto;
        }

        public async Task AddToCartAsync(AddToCartRequestDto request, ClaimsPrincipal user)
        {
            var cart = await GetOrCreateCartAsync(user);
            var product = await _context.SanPhams.FindAsync(request.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            var cartItem = cart.ChiTietGioHangs.FirstOrDefault(ci => ci.IdSp == request.ProductId);

            if (cartItem != null)
            {
                // Item exists, update quantity
                cartItem.SoLuong += request.Quantity;
            }
            else
            {
                // Item does not exist, add new
                cartItem = new ChiTietGioHang
                {
                    IdGh = cart.IdGh,
                    IdSp = request.ProductId,
                    SoLuong = request.Quantity
                };
                _context.ChiTietGioHangs.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemAsync(UpdateCartItemRequestDto request, ClaimsPrincipal user)
        {
            var cart = await GetOrCreateCartAsync(user);
            var cartItem = cart.ChiTietGioHangs.FirstOrDefault(ci => ci.IdSp == request.ProductId);

            if (cartItem == null)
            {
                throw new KeyNotFoundException("Product not found in cart.");
            }

            if (request.Quantity > 0)
            {
                cartItem.SoLuong = request.Quantity;
            }
            else
            {
                // Remove item if quantity is 0 or less
                _context.ChiTietGioHangs.Remove(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(int productId, ClaimsPrincipal user)
        {
            var cart = await GetOrCreateCartAsync(user);
            var cartItem = cart.ChiTietGioHangs.FirstOrDefault(ci => ci.IdSp == productId);

            if (cartItem == null)
            {
                throw new KeyNotFoundException("Product not found in cart.");
            }

            _context.ChiTietGioHangs.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }
}
