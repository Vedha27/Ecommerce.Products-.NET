using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Dto
{
    public class ProductFilterRequestDto
    {
        public string? SearchTerm { get; set; }          
        public string? Category { get; set; }            
        public string? Brand { get; set; }               
        public decimal? MinPrice { get; set; }           
        public decimal? MaxPrice { get; set; }           
        public string? SortBy { get; set; }              
        public bool IsAscending { get; set; } = true;    
        public int PageNumber { get; set; } = 1;        
        public int PageSize { get; set; } = 10;
    }
}
