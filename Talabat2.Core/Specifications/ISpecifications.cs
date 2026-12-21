using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Specifications
{
    public interface ISpecifications<T> where T : BaseEntity
    {
        public Expression<Func<T , bool>>? Criteria { get; set; }  // Criteria --> Filter data based on conditions (  شرط الفلترة )

        public List<Expression<Func<T, object>>> Includes { get; set; }   // Includes --> Include Navigation properties (  جلب البيانات المرتبطة بالكيان )


        // For Sorting
        public Expression<Func<T , object>>? OrderBy { get; set; }

        public Expression<Func<T , object>>? OrderByDescending { get; set; }


        // For Pagination
        public int Take { get; set; }  // number of items to take
        public int Skip { get; set; }  // number of items to skip
        public bool IsPagingEnabled { get; set; }  // to check if pagination is enabled or not


    }
}
