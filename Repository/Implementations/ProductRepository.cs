using Entities.Dto;
using Entities.MainModels;
using Entities.ProdDbContext;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _productDbContext;

        public ProductRepository(ProductDbContext productDbContext)
        {
            _productDbContext = productDbContext;
        }
        public async Task<Product> AddProductAsync(Product product)
        {
            await _productDbContext.Products.AddAsync(product);
            await _productDbContext.SaveChangesAsync();
            return product;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productDbContext.Products.ToListAsync();
        }
        public async Task<Product?> GetProductByUniqueId(Guid productUniqueId)
        {
            return await _productDbContext.Products.FirstOrDefaultAsync(p => p.ProductUniqueId == productUniqueId);
        }
        public async Task<Product> UpdateProductAsync(Guid productUniqueId, Product product)
        {
            var existingProduct = await _productDbContext.Products.FirstOrDefaultAsync(p => p.ProductUniqueId == productUniqueId);

            if (existingProduct == null) return null;

            existingProduct.ProductName = product.ProductName;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.BrandId = product.BrandId;
            await _productDbContext.SaveChangesAsync();
            return existingProduct;
        }

        public async Task<IEnumerable<Product?>> GetAllProductsByConditionAsync(ProductFilterRequestDto filter)
        {
            var query = _productDbContext.Products.AsQueryable();
            
            if(!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(p => p.ProductName.Contains(filter.SearchTerm) || (p.Description != null && p.Description.Contains(filter.SearchTerm)));
            }
            if(!string.IsNullOrEmpty(filter.Category))
            {
                query = query.Where(p => p.Category != null && p.Category.CategoryName == filter.Category);
            }
            if(!string.IsNullOrEmpty(filter.Brand))
            {
                query = query.Where(p => p.Brand != null && p.Brand.BrandName == filter.Brand);
            }
            if(filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }
            if(filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            if(!string.IsNullOrEmpty(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "price" => filter.IsAscending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                    "name" => filter.IsAscending ? query.OrderBy(p => p.ProductName) : query.OrderByDescending(p => p.ProductName),
                    _ => query
                };
            }

            
            return await query.ToListAsync();
        }


        public async Task<bool> DeleteProductAsync(Guid productUniqueId)
        {
            var product = await _productDbContext.Products.FirstOrDefaultAsync(p => p.ProductUniqueId == productUniqueId);
            if (product == null) return false;

            _productDbContext.Products.Remove(product);
            await _productDbContext.SaveChangesAsync();
            return true;
        }
    }
}
