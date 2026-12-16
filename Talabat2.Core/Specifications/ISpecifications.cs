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


    }
}
