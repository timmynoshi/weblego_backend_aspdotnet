using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using weblego_backend_aspdotnet.Configurations;
using weblego_backend_aspdotnet.Data;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Models.Entities;
using weblego_backend_aspdotnet.Services.Interfaces;
using weblego_backend_aspdotnet.Services;

namespace weblego_backend_aspdotnet.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly WebLegoContext _context;
        private readonly ProductImageOptions _imageOptions;
        private readonly string _contentRootPath;
        private readonly ChatbotService _chatbotService;

        public ProductService(
            WebLegoContext context,
            IOptions<ProductImageOptions> imageOptions,
            IWebHostEnvironment environment,
            ChatbotService chatbotService)
        {
            _context = context;
            _imageOptions = imageOptions.Value;
            _contentRootPath = environment.ContentRootPath;
            _chatbotService = chatbotService;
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

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string? keyword, int limit = 20)
        {
            var query = _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var normalized = keyword.Trim();
                var likePattern = $"%{normalized}%";

                query = query.Where(sp =>
                    EF.Functions.Like(sp.TenSp ?? string.Empty, likePattern) ||
                    EF.Functions.Like(sp.MaSp ?? string.Empty, likePattern) ||
                    (sp.ChuDeNavigation != null && EF.Functions.Like(sp.ChuDeNavigation.TenChuDe ?? string.Empty, likePattern))
                );
            }

            var results = await query
                .OrderBy(sp => sp.TenSp)
                .Take(Math.Max(1, Math.Min(limit, 50)))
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

            return results;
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

        public async Task<IEnumerable<ProductThemeDto>> GetProductThemesAsync()
        {
            var themes = await _context.ChuDes
                .AsNoTracking()
                .Select(cd => new
                {
                    Id = cd.IdCd,
                    Name = cd.TenChuDe ?? string.Empty,
                })
                .OrderBy(cd => cd.Name)
                .ToListAsync();

            return themes.Select(cd => new ProductThemeDto
            {
                Id = cd.Id,
                Name = cd.Name,
                FolderName = NormalizeThemeFolderName(cd.Name)
            });
        }

        public async Task<IEnumerable<AdminProductDto>> GetAdminProductsAsync()
        {
            var products = await _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .OrderByDescending(sp => sp.IdSp)
                .ToListAsync();

            return products.Select(MapToAdminProductDto);
        }

        public async Task<AdminProductDto?> GetAdminProductByIdAsync(int id)
        {
            var product = await _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .FirstOrDefaultAsync(sp => sp.IdSp == id);

            return product == null ? null : MapToAdminProductDto(product);
        }

        public async Task<AdminProductDto> CreateAdminProductAsync(AdminProductUpsertRequestDto request)
        {
            if (await _context.SanPhams.AnyAsync(sp => sp.MaSp == request.ProductCode))
            {
                throw new InvalidOperationException("Mã sản phẩm đã tồn tại");
            }

            var product = new SanPham
            {
                MaSp = request.ProductCode,
                TenSp = request.Name,
                ChuDe = request.ThemeId,
                DoTuoi = request.Age,
                DonGia = request.Price,
                SoLuongGach = request.BrickCount,
                SltonKho = request.Stock,
            };

            _context.SanPhams.Add(product);
            await _context.SaveChangesAsync();

            // Notify chatbot about new product
            await _chatbotService.NotifyProductUpdated("product_created", product.IdSp, MapToAdminProductDto(product));

            return MapToAdminProductDto(product);
        }

        public async Task<AdminProductDto?> UpdateAdminProductAsync(int id, AdminProductUpsertRequestDto request)
        {
            var product = await _context.SanPhams
                .Include(sp => sp.HinhAnhSanPhams)
                .FirstOrDefaultAsync(sp => sp.IdSp == id);

            if (product == null)
            {
                return null;
            }

            if (!string.Equals(product.MaSp, request.ProductCode, StringComparison.OrdinalIgnoreCase) &&
                await _context.SanPhams.AnyAsync(sp => sp.MaSp == request.ProductCode && sp.IdSp != id))
            {
                throw new InvalidOperationException("Mã sản phẩm đã tồn tại");
            }

            product.MaSp = request.ProductCode;
            product.TenSp = request.Name;
            product.ChuDe = request.ThemeId;
            product.DoTuoi = request.Age;
            product.DonGia = request.Price;
            product.SoLuongGach = request.BrickCount;
            product.SltonKho = request.Stock;

            await _context.SaveChangesAsync();

            _context.Entry(product).Reference(p => p.ChuDeNavigation).Load();
            _context.Entry(product).Collection(p => p.HinhAnhSanPhams).Load();

            // Notify chatbot about updated product
            await _chatbotService.NotifyProductUpdated("product_updated", product.IdSp, MapToAdminProductDto(product));

            return MapToAdminProductDto(product);
        }

        public async Task<bool> DeleteAdminProductAsync(int id)
        {
            var product = await _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .FirstOrDefaultAsync(sp => sp.IdSp == id);

            if (product == null)
            {
                return false;
            }

            DeleteImageFiles(product);

            _context.HinhAnhSanPhams.RemoveRange(product.HinhAnhSanPhams);
            _context.SanPhams.Remove(product);

            await _context.SaveChangesAsync();
            
            // Notify chatbot about deleted product
            await _chatbotService.NotifyProductUpdated("product_deleted", id);
            
            return true;
        }

        public async Task<IReadOnlyList<ProductImageDto>> UploadProductImagesAsync(int productId, IReadOnlyCollection<IFormFile> files, int? startingOrder = null)
        {
            if (files == null || files.Count == 0)
            {
                return Array.Empty<ProductImageDto>();
            }

            var product = await _context.SanPhams
                .Include(sp => sp.ChuDeNavigation)
                .Include(sp => sp.HinhAnhSanPhams)
                .FirstOrDefaultAsync(sp => sp.IdSp == productId);

            if (product == null)
            {
                throw new KeyNotFoundException("Không tìm thấy sản phẩm");
            }

            var themeFolder = NormalizeThemeFolderName(product.ChuDeNavigation?.TenChuDe);
            if (string.IsNullOrWhiteSpace(themeFolder))
            {
                throw new InvalidOperationException("Sản phẩm chưa có chủ đề hợp lệ");
            }

            var productCode = product.MaSp ?? product.IdSp.ToString();
            var productFolder = Path.Combine(GetImageRootPath(), themeFolder, productCode);
            Directory.CreateDirectory(productFolder);

            if (startingOrder.HasValue)
            {
                var imagesToReplace = product.HinhAnhSanPhams
                    .Where(img => (img.ThuTu ?? int.MaxValue) >= startingOrder.Value)
                    .ToList();
                foreach (var img in imagesToReplace)
                {
                    DeletePhysicalFile(productFolder, img.UrlHinhAnh);
                }
                _context.HinhAnhSanPhams.RemoveRange(imagesToReplace);
            }

            var currentMaxOrder = product.HinhAnhSanPhams.Any()
                ? product.HinhAnhSanPhams.Max(img => img.ThuTu ?? 0)
                : 0;

            var nextOrder = startingOrder.HasValue ? startingOrder.Value : currentMaxOrder + 1;
            var savedImages = new List<ProductImageDto>();

            foreach (var file in files)
            {
                var extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(extension))
                {
                    extension = ".webp";
                }

                var normalizedExtension = extension.ToLowerInvariant();
                var fileName = $"{productCode}_{nextOrder}{normalizedExtension}";
                var filePath = Path.Combine(productFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var imageEntity = new HinhAnhSanPham
                {
                    IdSp = product.IdSp,
                    UrlHinhAnh = fileName,
                    ThuTu = nextOrder,
                };

                _context.HinhAnhSanPhams.Add(imageEntity);
                savedImages.Add(new ProductImageDto
                {
                    Id = imageEntity.IdHasp,
                    Url = fileName,
                    Order = nextOrder,
                    IsPrimary = nextOrder == 1,
                });

                if (nextOrder == 1)
                {
                    product.HinhAnhSp = fileName;
                }

                nextOrder++;
            }

            await _context.SaveChangesAsync();

            return savedImages;
        }

        private AdminProductDto MapToAdminProductDto(SanPham product)
        {
            return new AdminProductDto
            {
                Id = product.IdSp,
                ProductCode = product.MaSp,
                Name = product.TenSp,
                ThemeId = product.ChuDe,
                ThemeName = product.ChuDeNavigation?.TenChuDe,
                Age = product.DoTuoi,
                Price = product.DonGia,
                BrickCount = product.SoLuongGach,
                Stock = product.SltonKho,
                PrimaryImage = product.HinhAnhSp,
                Images = product.HinhAnhSanPhams
                    .OrderBy(img => img.ThuTu)
                    .Select(img => new ProductImageDto
                    {
                        Id = img.IdHasp,
                        Url = img.UrlHinhAnh,
                        Order = img.ThuTu ?? 0,
                        IsPrimary = (img.ThuTu ?? 0) == 1
                    })
                    .ToList()
            };
        }

        private string NormalizeThemeFolderName(string? themeName)
        {
            if (string.IsNullOrWhiteSpace(themeName))
            {
                return string.Empty;
            }

            var alphanumeric = Regex.Replace(themeName, "[^a-zA-Z0-9]", "");
            return string.IsNullOrWhiteSpace(alphanumeric) ? themeName : alphanumeric;
        }

        private string GetImageRootPath()
        {
            if (!string.IsNullOrWhiteSpace(_imageOptions.RootPath))
            {
                if (Path.IsPathRooted(_imageOptions.RootPath))
                {
                    return _imageOptions.RootPath;
                }

                return Path.GetFullPath(Path.Combine(_contentRootPath, _imageOptions.RootPath));
            }

            return Path.Combine(_contentRootPath, "wwwroot", "product_images");
        }

        private void DeleteImageFiles(SanPham product)
        {
            var themeFolder = NormalizeThemeFolderName(product.ChuDeNavigation?.TenChuDe);
            if (string.IsNullOrWhiteSpace(themeFolder))
            {
                return;
            }

            var productCode = product.MaSp ?? product.IdSp.ToString();
            var productFolder = Path.Combine(GetImageRootPath(), themeFolder, productCode);
            if (!Directory.Exists(productFolder))
            {
                return;
            }

            Directory.Delete(productFolder, true);
        }

        private void DeletePhysicalFile(string productFolder, string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            var fullPath = Path.Combine(productFolder, fileName);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}