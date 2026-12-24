using System;
using System.Collections.Generic;
using System.Text;
using Talabat2.Core.Entities;

namespace Talabat2.Core.Repositories.Contract
{
    public interface IBasketRepository
    {

        // Get a basket for a specific user
        Task<CustomerBasket?> GetBasketAsync(string basketId);


        // Create or Update a basket for a specific user
        Task<CustomerBasket?> CreateOrUpdateBasket(CustomerBasket basket);

        // Delete a basket for a specific user
        Task<bool> DeleteBasketAsync(string basketId);
    }
}
