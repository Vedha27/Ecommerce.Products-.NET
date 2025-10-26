using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.ResponseModels
{
   public class ProductResponseModel
    {
        public Guid ProductUniqueId { get; set; }
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        
        public string BrandName { get; set; }

        public string CategoryName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
