using Entities.Dto;
using Entities.MainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByUniqueId(Guid productUniqueId);

        Task<Product> AddProductAsync(Product product);

        Task<Product> UpdateProductAsync(Guid productUniqueId, Product product);

        Task<bool> DeleteProductAsync(Guid productUniqueId);

        Task<IEnumerable<Product>> GetAllProductsByConditionAsync(ProductFilterRequestDto filter);

    }
}
