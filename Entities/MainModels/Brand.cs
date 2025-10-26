using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.MainModels
{
    [Table("Brand")]
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }

        [Required, MaxLength(100)]
        public string BrandName { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        public virtual ICollection<Product>? Products { get; set; }
    }
}
