
using Entities.Dto;
using Entities.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseModel>> GetAllProductsAsync();
        Task<ProductResponseModel> GetProductByUniqueId(Guid productUniqueId);
        Task<ProductResponseModel> AddProductAsync(ProductAddRequestDto product);
        Task<ProductResponseModel> UpdateProductAsync(Guid productUniqueId, ProductAddRequestDto product);
        Task<bool> DeleteProductAsync(Guid productUniqueId);

        Task<IEnumerable<ProductResponseModel>> GetAllProductsByConditionAsync(ProductFilterRequestDto filter);
    }
}
