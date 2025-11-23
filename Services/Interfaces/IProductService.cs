using Microsoft.AspNetCore.Http;
using weblego_backend_aspdotnet.Models.DTOs;

namespace weblego_backend_aspdotnet.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProductsAsync();
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string? keyword, int limit = 20);
        Task<ProductDto> GetProductByIdAsync(string id);

        Task<IEnumerable<ProductThemeDto>> GetProductThemesAsync();
        Task<IEnumerable<AdminProductDto>> GetAdminProductsAsync();
        Task<AdminProductDto?> GetAdminProductByIdAsync(int id);
        Task<AdminProductDto> CreateAdminProductAsync(AdminProductUpsertRequestDto request);
        Task<AdminProductDto?> UpdateAdminProductAsync(int id, AdminProductUpsertRequestDto request);
        Task<bool> DeleteAdminProductAsync(int id);
        Task<IReadOnlyList<ProductImageDto>> UploadProductImagesAsync(int productId, IReadOnlyCollection<IFormFile> files, int? startingOrder = null);
    }
}
