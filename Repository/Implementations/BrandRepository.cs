using Entities.MainModels;
using Entities.ProdDbContext;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Implementations
{
   public class BrandRepository : IBrandRepository
    {
        private readonly ProductDbContext _context;

        public BrandRepository(ProductDbContext context)
        {
            _context = context;
        }

        public async Task<Brand?> GetBrandByNameAsync(string brandName)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(b => b.BrandName == brandName);
        }
    }
}
