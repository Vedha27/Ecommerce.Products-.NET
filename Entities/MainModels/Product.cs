using Entities.MainModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.MainModels
{
    [Table("Product")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public Guid ProductUniqueId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(150)]
        public string ProductName { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int BrandId { get; set; }

        [Required]
        public int VendorId { get; set; } 

        [MaxLength(500)]
        public string? ImageUrl { get; set; }  

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public virtual ProductCategory? Category { get; set; }
        public virtual Brand? Brand { get; set; }
        public virtual ICollection<ProductReview>? Reviews { get; set; }
    }
}
