using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat2.Core.Entities
{
    public class CustomerBasket
    {
        public string Id { get; set; }

        public List<BasketItem> Items { get; set; } = new List<BasketItem>();

        public CustomerBasket()
        {
        }

        public CustomerBasket( string basketId)
        {
            Id = basketId;
            Items = new List<BasketItem>();
        }
    }
}
