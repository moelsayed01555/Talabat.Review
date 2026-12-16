using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;
using Talabat2.Core.Specifications;

namespace Talabat2.Repository
{
    public class SpecificationsEvaluator<T> where T : BaseEntity 
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecifications<T> spec)  // بياخد الاستعلام والـ Specification، ويرجّع استعلام جديد بعد تطبيق الشروط.
        {
            var query = inputQuery;


            // Apply criteria if it exists
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }


            // Apply includes
            query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));
            return query;
        }
    }
}
