using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Talabat2.Core.Entities;
using Talabat2.Core.Repositories.Contract;

namespace Talabat2.Repository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer redis)   // IConnectionMultiplexer  --> (الاتصال الفعلي بسيرفر Redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var basket = await _database.StringGetAsync(basketId);

            if(basket.IsNullOrEmpty)
            {
                return null;
            }

            return JsonSerializer.Deserialize<CustomerBasket>(basket.ToString());
        }



        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            return await _database.KeyDeleteAsync(basketId);
        }




        public async Task<CustomerBasket?> CreateOrUpdateBasket(CustomerBasket basket)
        {
            var createdOrUpdated = await _database.StringSetAsync(basket.Id, JsonSerializer.Serialize(basket), TimeSpan.FromDays(30));

            if (createdOrUpdated == false) return null;

            return await GetBasketAsync(basket.Id);
        }

        
        
    }
}
