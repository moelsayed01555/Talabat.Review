using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Specifications.Product_Specs
{
    // كلاس عشان نحسب عدد العناصر كلها اللي راجعه من ال filteration
    // هنا الشرط علي ال criteria بس
    // مش محتاجين شرط ال includes , pagination

    public class ProductWithFiltersForCountSpecifications : BaseSpecifications<Product>
    {
        public ProductWithFiltersForCountSpecifications(ProductSpecParams specParams)
            : base(p =>
                (string.IsNullOrEmpty(specParams.Search) || p.Name.Contains(specParams.Search)) &&
                (!specParams.BrandId.HasValue || p.ProductBrandId == specParams.BrandId.Value) &&
                (!specParams.CategoryId.HasValue || p.ProductCategoryId == specParams.CategoryId.Value))
        {
        }
    }
}
