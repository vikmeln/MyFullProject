using OnlineTechStore.DTOs.Product;

namespace OnlineTechStore.Services.Interface
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
        Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto);
        Task DeactivateAsync(int id);
        Task<PagedResult<ProductResponseDto>> GetActiveAsync(ProductQueryParameters parameters);
        Task<List<AdminProductResponseDto>> GetAllAsync();
        Task<AdminProductResponseDto> GetByIdForAdminAsync(int id);
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task<PagedResult<AdminProductResponseDto>> GetAllPagedAsync(ProductQueryParameters parameters);

    }
}
