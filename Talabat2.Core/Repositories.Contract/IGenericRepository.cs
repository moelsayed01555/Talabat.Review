using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;
using Talabat2.Core.Specifications;

namespace Talabat2.Core.Repositories.Contract
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetAsync(int id);

        Task<IReadOnlyList<T>> GetAllAsync();

        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec);

        Task<T?> GetWithSpecAsync(ISpecifications<T> spec);

        Task<int> CountAsync(ISpecifications<T> spec);   // count all items that match the criteria in the spec
    }
}
