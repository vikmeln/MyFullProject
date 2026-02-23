using Microsoft.EntityFrameworkCore;
using OnlineTechStore.DTOs.Product;
using OnlineTechStore.Exceptions;
using OnlineTechStore.Models;
using OnlineTechStore.Services;

namespace OnlineTechStore.Tests.Services
{
    public class ProductServiceTests
    {
        private AuthDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateProduct()
        {
            var context = GetDbContext();
            var service = new ProductService(context);
            var dto = new OnlineTechStore.DTOs.Product.CreateProductDto
            {
                Name = "Test Product",
                Description = "Test Description",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://image.com"
            };
            var result = await service.CreateAsync(dto);
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            var productInDb = await context.Products.FirstOrDefaultAsync();
            Assert.NotNull(productInDb);
            Assert.Equal(100, productInDb.Price);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateProductCorrectly()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Old Name",
                Description = "Old Description",
                Price = 100,
                Stock = 5,
                ImageUrl = "https://old.com/image.jpg",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var updateDto = new UpdateProductDto
            {
                Name = "New Name",
                Description = "New Description",
                Price = 200,
                Stock = 10,
                ImageUrl = "https://new.com/image.jpg",
                IsActive = false
            };
            var result = await service.UpdateAsync(product.Id, updateDto);
            Assert.Equal("New Name", result.Name);
            Assert.Equal(200, result.Price);
            Assert.Equal("https://new.com/image.jpg", result.ImageUrl);
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal("New Name", updatedProduct.Name);
            Assert.Equal(200, updatedProduct.Price);
            Assert.Equal(10, updatedProduct.Stock);
            Assert.Equal("https://new.com/image.jpg", updatedProduct.ImageUrl);
            Assert.False(updatedProduct.IsActive);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowNotFound_WhenProductDoesNotExist()
        {
            var context = GetDbContext();
            var service = new ProductService(context);
            var dto = new UpdateProductDto
            {
                Name = "New Name"
            };
            await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateAsync(999, dto));
        }

        [Fact]
        public async Task DeactivateAsync_ShouldSetIsActiveFalse()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Test",
                Description = "Test Description",
                Price = 100,
                Stock = 5,
                ImageUrl = "https://old.com/image.jpg",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            await service.DeactivateAsync(product.Id);
            var updated = await context.Products.FindAsync(product.Id);
            Assert.False(updated.IsActive);
        }

        [Fact]
        public async Task DeactivateAsync_ShouldThrowNotFound()
        {
            var context = GetDbContext();
            var service = new ProductService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.DeactivateAsync(999));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnActiveProduct()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Test",
                Description = "Test Description",
                Price = 100,
                Stock = 5,
                ImageUrl = "https://old.com/image.jpg",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var result = await service.GetByIdAsync(product.Id);
            Assert.Equal("Test", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrow_WhenProductInactive()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Hidden",
                Description = "Test Description",
                Price = 50,
                Stock = 3,
                ImageUrl = "http://test.com",
                IsActive = false
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(1));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrow_WhenProductNotExists()
        {
            var context = GetDbContext();
            var service = new ProductService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(999));
        }

        [Fact]
        public async Task GetActiveAsync_ShouldReturnPagedResult()
        {
            var context = GetDbContext();
            for (int i = 1; i <= 10; i++)
            {
                context.Products.Add(new Product
                {
                    Name = "Product " + i,
                    Description = "Description " + i,
                    Price = 10 * i,
                    Stock = 5,
                    ImageUrl = "http://test.com",
                    IsActive = true
                });
            }
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                Page = 1,
                PageSize = 5
            };
            var result = await service.GetActiveAsync(parameters);
            Assert.Equal(5, result.Items.Count);
            Assert.Equal(10, result.TotalCount);
            Assert.Equal(1, result.Page);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldFilterByMinPrice()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Cheap",
                Description = "Cheap product",
                Price = 10,
                Stock = 5,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "Expensive",
                Description = "Expensive product",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test2.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                MinPrice = 50,
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetActiveAsync(parameters);
            Assert.Single(result.Items);
            Assert.Equal("Expensive", result.Items.First().Name);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldFilterByMaxPrice()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Cheap",
                Description = "Cheap product",
                Price = 10,
                Stock = 5,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "Expensive",
                Description = "Expensive product",
                Price = 200,
                Stock = 5,
                ImageUrl = "http://test2.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                MaxPrice = 50,
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetActiveAsync(parameters);
            Assert.Single(result.Items);
            Assert.Equal("Cheap", result.Items.First().Name);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldFilterBySearch()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "iPhone 15",
                Description = "Phone",
                Price = 1000,
                Stock = 5,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "Samsung TV",
                Description = "TV",
                Price = 500,
                Stock = 5,
                ImageUrl = "http://test2.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                Search = "iPhone",
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetActiveAsync(parameters);
            Assert.Single(result.Items);
            Assert.Equal("iPhone 15", result.Items.First().Name);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldReturnEmpty_WhenNoMatches()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Test",
                Description = "Test",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                MinPrice = 1000,
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetActiveAsync(parameters);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProducts()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "A",
                Description = "Desc A",
                Price = 10,
                Stock = 1,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "B",
                Description = "Desc B",
                Price = 20,
                Stock = 2,
                ImageUrl = "http://test2.com",
                IsActive = false
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var result = await service.GetAllAsync();
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetByIdForAdminAsync_ShouldReturnProduct()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "AdminTest",
                Description = "Admin description",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test.com",
                IsActive = false
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var result = await service.GetByIdForAdminAsync(product.Id);
            Assert.Equal("AdminTest", result.Name);
            Assert.Equal("Admin description", result.Description);
        }

        [Fact]
        public async Task GetByIdForAdminAsync_ShouldThrow_WhenNotFound()
        {
            var context = GetDbContext();
            var service = new ProductService(context);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                service.GetByIdForAdminAsync(999));
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldReturnCorrectPage()
        {
            var context = GetDbContext();
            for (int i = 1; i <= 5; i++)
            {
                context.Products.Add(new Product
                {
                    Name = $"Product {i}",
                    Description = $"Desc {i}",
                    Price = 10 * i,
                    Stock = 5,
                    ImageUrl = "http://test.com",
                    IsActive = true
                });
            }
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                Page = 2,
                PageSize = 2
            };
            var result = await service.GetAllPagedAsync(parameters);
            Assert.Equal(5, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.True(result.Items[0].Id > result.Items[1].Id);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldFilterByMinPrice()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Cheap",
                Description = "Cheap",
                Price = 10,
                Stock = 5,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "Expensive",
                Description = "Expensive",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test2.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                MinPrice = 50,
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetAllPagedAsync(parameters);
            Assert.Single(result.Items);
            Assert.Equal("Expensive", result.Items.First().Name);
        }

        [Fact]
        public async Task GetAllPagedAsync_ShouldFilterBySearch()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "iPhone 15",
                Description = "Phone",
                Price = 1000,
                Stock = 5,
                ImageUrl = "http://test1.com",
                IsActive = true
            });
            context.Products.Add(new Product
            {
                Name = "Samsung TV",
                Description = "TV",
                Price = 500,
                Stock = 5,
                ImageUrl = "http://test2.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new ProductService(context);
            var parameters = new ProductQueryParameters
            {
                Search = "iPhone",
                Page = 1,
                PageSize = 10
            };
            var result = await service.GetAllPagedAsync(parameters);
            Assert.Single(result.Items);
            Assert.Equal("iPhone 15", result.Items.First().Name);
        }
    }
}
