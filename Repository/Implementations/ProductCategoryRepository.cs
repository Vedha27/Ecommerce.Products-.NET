using Entities.MainModels;
using Entities.ProdDbContext;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly ProductDbContext _context;
        public ProductCategoryRepository(ProductDbContext context)
        {
            _context = context;
        }

        public Task<ProductCategory> GetCategoryByNameAsync(string categoryName)
        {
           var category = _context.ProductCategories
                .FirstOrDefaultAsync(c => c.CategoryName == categoryName);

           return category;
        }
    }
}
