using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat2.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;    // string not ( string? ) because product name is required and cannot be null
        public string Description { get; set; } = null!;    
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = null!;    


        public int ProductBrandId { get; set; }   // fk
        public ProductBrand ProductBrand { get; set; } = null!;   // navigation property


        public int ProductCategoryId { get; set; }  // fk
        public ProductCategory ProductCategory { get; set; } = null!;  // navigation property
    }
}
