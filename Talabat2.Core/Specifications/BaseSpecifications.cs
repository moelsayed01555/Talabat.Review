using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Specifications
{
    public class BaseSpecifications<T> : ISpecifications<T> where T : BaseEntity
    {
      
        public Expression<Func<T, bool>>? Criteria { get ; set ; }

        public List<Expression<Func<T, object>>> Includes { get ; set ; } = new List<Expression<Func<T, object>>>();

        /// we have two options ( crieria is null) & ( crieria is not null)
        /// var allSpec = new BaseSpecifications<Product>();                  // كل المنتجات
        ///var oneSpec = new BaseSpecifications<Product>(p => p.Id == 5);    // منتج رقم 5
        


        // Constructor for the case when criteria is null
        public BaseSpecifications()
        {
            // criteria is null ( select all items without filteration )
        }


        // Constructor for the case when criteria is not null
        // ex. where(x => x.Id == 1)
        public BaseSpecifications(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }


    }
}
