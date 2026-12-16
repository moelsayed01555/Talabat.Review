using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Specifications.Product_Specs
{
    public class ProductWithBrandAndCategorySpecifications : BaseSpecifications<Product>
    {
        // Get all products ( criteria is null)
        public ProductWithBrandAndCategorySpecifications()
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductCategory);
        }


        // Get product by Id ( criteria is not null)
        public ProductWithBrandAndCategorySpecifications( int id)
            : base(p => p.Id == id)
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductCategory);
        }

    }
}
