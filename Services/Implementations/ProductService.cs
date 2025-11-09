using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly WebLegoContext _context;

        public ProductService(WebLegoContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsAsync()
        {
            var products = await _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .Select(sp => new ProductDto
                {
                    Id = sp.IdSp,
                    MaSP = sp.MaSp,
                    TenSP = sp.TenSp,
                    TenChuDe = sp.ChuDeNavigation.TenChuDe,
                    DoTuoi = sp.DoTuoi,
                    DonGia = sp.DonGia ?? 0,
                    HinhAnhChinh = sp.HinhAnhSanPhams.FirstOrDefault(hasp => hasp.ThuTu == 1) != null 
                        ? sp.HinhAnhSanPhams.FirstOrDefault(hasp => hasp.ThuTu == 1).UrlHinhAnh 
                        : null,
                    HinhAnhPhu = sp.HinhAnhSanPhams.Where(hasp => hasp.ThuTu != 1).Select(hasp => hasp.UrlHinhAnh).ToList(),
                    MoTa = null,
                    SoLuong = sp.SltonKho,
                    SoLuongGach = sp.SoLuongGach
                })
                .ToListAsync();

            return products;
        }

        public async Task<ProductDto> GetProductByIdAsync(string maSp)
        {
            var product = await _context.SanPhams
                .Where(p => p.MaSp == maSp)
                .Select(p => new ProductDto
                {
                    Id = p.IdSp,
                    MaSP = p.MaSp,
                    TenSP = p.TenSp,
                    TenChuDe = p.ChuDeNavigation.TenChuDe,
                    DoTuoi = p.DoTuoi,
                    DonGia = p.DonGia ?? 0,
                    HinhAnhChinh = p.HinhAnhSp,
                    SoLuongGach = p.SoLuongGach,
                    HinhAnhPhu = p.HinhAnhSanPhams.Where(h => h.ThuTu != 1).OrderBy(h => h.ThuTu).Select(h => h.UrlHinhAnh).ToList()
                })
                .FirstOrDefaultAsync();

            return product;
        }
    }
}