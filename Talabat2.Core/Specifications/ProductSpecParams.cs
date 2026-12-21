using System;
using System.Collections.Generic;
using System.Text;


namespace Talabat2.Core.Specifications
{
    public class ProductSpecParams
    {
        public string? Sort { get; set; }          // for sorting


        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }

        public string? Search { get; set; }        // for searching

        public int PageIndex { get; set; } = 1;    // for pagination


        // for pagination
        private const int MaxPageSize = 10;
        private int pageSize = 5; //default = 5

        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxPageSize ? MaxPageSize : value; }  // if value > 10 set value=10 else set value
        }
    }
}
