using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Specifications.Product_Specs
{
    public class ProductWithBrandAndCategorySpecifications : BaseSpecifications<Product>
    {
        // Get all products ( criteria is null)
        public ProductWithBrandAndCategorySpecifications(ProductSpecParams specParams)
            : base( p =>
                  (string.IsNullOrEmpty(specParams.Search) || p.Name.Contains(specParams.Search)) &&                  // applying searching
                  (!specParams.BrandId.HasValue || p.ProductBrandId == specParams.BrandId.Value) &&                   // applying filteration
                  (!specParams.CategoryId.HasValue || p.ProductCategoryId == specParams.CategoryId.Value))            // applying filteration
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductCategory);

            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDescending(p => p.Price);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }

            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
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
