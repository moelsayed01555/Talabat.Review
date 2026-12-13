using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat2.Core.Entities
{
    public class ProductBrand : BaseEntity
    {
        public string Name { get; set; } = null!;    // string not ( string? ) because brand name is required and cannot be null
                                                     
    }
}
