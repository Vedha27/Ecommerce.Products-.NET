using Entities.MainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
  public interface IBrandRepository
    {
        Task<Brand> GetBrandByNameAsync(string brandName);
    }
}
