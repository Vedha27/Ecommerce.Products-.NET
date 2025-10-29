using Entities.Dto;
using Entities.MainModels;
using Entities.ResponseModels;
using Repository.Interfaces;
using Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IProductCategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;

        public ProductService(IProductRepository repo,IProductCategoryRepository categoryRepository,IBrandRepository brandRepo)
        {
            _repo = repo;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepo;
        }

        public async Task<ProductResponseModel> AddProductAsync(ProductAddRequestDto product)
        {
            var category= await _categoryRepository.GetCategoryByNameAsync(product.CategoryName);

            if(category == null)
            {
                throw new Exception($"Category '{product.CategoryName}' does not exist.");
            }

            var brand = await _brandRepository.GetBrandByNameAsync(product.BrandName);

            if(brand == null)
            {
                throw new Exception($"Brand '{product.BrandName}' does not exist.");
            }

            var newProduct = new Product
            {
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = category.CategoryId,
                BrandId = brand.BrandId
            };

            var addedProduct = await _repo.AddProductAsync(newProduct);
            return new ProductResponseModel
            {
                ProductUniqueId = addedProduct.ProductUniqueId,
                ProductName = addedProduct.ProductName,
                Description = addedProduct.Description,
                Price = addedProduct.Price,
                ImageUrl= addedProduct.ImageUrl,
                CategoryName =addedProduct.Category.CategoryName,
                BrandName=addedProduct.Brand.BrandName,
                StockQuantity = addedProduct.StockQuantity,
                CreatedAt = addedProduct.CreatedAt
            };
        }

        public async Task<bool> DeleteProductAsync(Guid productUniqueId)
        {
            return await _repo.DeleteProductAsync(productUniqueId);
        }

        public async Task<IEnumerable<ProductResponseModel>> GetAllProductsAsync()
        {
            var products = await _repo.GetAllProductsAsync();
            return products.Select(p => new ProductResponseModel
            {
                ProductUniqueId = p.ProductUniqueId,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                BrandName=p.Brand.BrandName,
                CategoryName=p.Category.CategoryName,
                CreatedAt = p.CreatedAt

            });
        }

        public async Task<ProductResponseModel> GetProductByUniqueId(Guid productUniqueId)
        {
            var product = await _repo.GetProductByUniqueId(productUniqueId);
            if (product == null) return null;

            return new ProductResponseModel
            {
                ProductUniqueId = product.ProductUniqueId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName=product.Category.CategoryName,
                BrandName=product.Brand.BrandName,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task<ProductResponseModel> UpdateProductAsync(Guid productUniqueId, ProductAddRequestDto product)
        {
            var category = await _categoryRepository.GetCategoryByNameAsync(product.CategoryName);
            var brand = await _brandRepository.GetBrandByNameAsync(product.BrandName);

            if (category == null)
            {
                throw new Exception($"Category '{product.CategoryName}' does not exist.");
            }

            if (brand == null)
            {
                throw new Exception($"Brand '{product.BrandName}' does not exist.");
            }

            var updatedProduct = new Product
            {
                ProductUniqueId = productUniqueId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = category.CategoryId,
                BrandId = brand.BrandId
            };

            var result = await _repo.UpdateProductAsync(productUniqueId, updatedProduct);
            if (result == null) return null;

            return new ProductResponseModel
            {
                ProductUniqueId = result.ProductUniqueId,
                ProductName = result.ProductName,
                Description = result.Description,
                Price = result.Price,
                StockQuantity = result.StockQuantity,
                CreatedAt = result.CreatedAt
            };
        }

        public async Task<IEnumerable<ProductResponseModel>> GetAllProductsByConditionAsync(ProductFilterRequestDto filter)
        {
            var products = await _repo.GetAllProductsByConditionAsync(filter);

            return products.Select(p => new ProductResponseModel
            {
                ProductUniqueId = p.ProductUniqueId,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                BrandName=p.Brand.BrandName,
                CategoryName=p.Category.CategoryName,
                CreatedAt = p.CreatedAt
            });
        }
    }
}
