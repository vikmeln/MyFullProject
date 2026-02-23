using Microsoft.EntityFrameworkCore;
using OnlineTechStore.DTOs.Product;
using OnlineTechStore.Exceptions;
using OnlineTechStore.Models;
using OnlineTechStore.Services.Interface;

namespace OnlineTechStore.Services
{
    public class ProductService : IProductService
    {
        private readonly AuthDbContext _context;
        public ProductService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl,
                IsActive = true
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };
        }

        public async Task<ProductResponseDto> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            if(dto.Name != null)
                product.Name = dto.Name;
            if (dto.Description != null)
                product.Description = dto.Description;
            if (dto.Price.HasValue)
                product.Price = dto.Price.Value;
            if(dto.Stock.HasValue)
                product.Stock = dto.Stock.Value;
            if(dto.IsActive.HasValue)
                product.IsActive = dto.IsActive.Value;
            if (dto.ImageUrl != null)
                product.ImageUrl = dto.ImageUrl;
            await _context.SaveChangesAsync();
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };
        }

        public async Task DeactivateAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new NotFoundException("Товар не найден");
            product.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<ProductResponseDto>> GetActiveAsync(ProductQueryParameters parameters)
        {
            var query = _context.Products
                .Where(p => p.IsActive)
                .AsQueryable();

            if (parameters.MinPrice.HasValue)
                query = query.Where(p => p.Price >= parameters.MinPrice.Value);

            if (parameters.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= parameters.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(parameters.Search))
                query = query.Where(p => p.Name.Contains(parameters.Search));

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                })
                .ToListAsync();

            return new PagedResult<ProductResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Where(p => p.IsActive && p.Id == id)
                .FirstOrDefaultAsync();
            if (product == null)
                throw new NotFoundException("Товар не найден");
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };
        }

        public async Task<List<AdminProductResponseDto>> GetAllAsync()
        {
            return await _context.Products
                .Select(p => new AdminProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    Stock = p.Stock,
                    IsActive = p.IsActive
                })
                .ToListAsync();
        }

        public async Task<AdminProductResponseDto> GetByIdForAdminAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) 
                throw new NotFoundException("Товар не найден");
            return new AdminProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Stock = product.Stock,
                IsActive = product.IsActive
            };
        }

        public async Task<PagedResult<AdminProductResponseDto>> GetAllPagedAsync(ProductQueryParameters parameters)
        {
            var query = _context.Products.AsQueryable();

            if (parameters.MinPrice.HasValue)
                query = query.Where(p => p.Price >= parameters.MinPrice.Value);

            if (parameters.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= parameters.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(parameters.Search))
                query = query.Where(p => p.Name.Contains(parameters.Search));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(p => new AdminProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    Stock = p.Stock,
                    IsActive = p.IsActive
                })
                .ToListAsync();

            return new PagedResult<AdminProductResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
        }
    }
}
