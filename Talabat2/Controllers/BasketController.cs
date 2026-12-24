using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat2.apis.DTOs;
using Talabat2.apis.Errors;
using Talabat2.Core.Entities;
using Talabat2.Core.Repositories.Contract;

namespace Talabat2.apis.Controllers
{ 
    public class BasketController : BaseApiController
    {
        private readonly IBasketRepository _basketRepo;
        private readonly IMapper _mapper;

        public BasketController(IBasketRepository basketRepo , IMapper mapper)
        {
            _basketRepo = basketRepo;
            _mapper = mapper;
        }



        [HttpGet]
        public async Task<ActionResult<CustomerBasketDto>> GetBasket(string basketId)
        {
            var basket = await _basketRepo.GetBasketAsync(basketId);

            if(basket == null) return NotFound(new ApiErrorResponse(404, "Basket not found"));

            var mappedBasket = _mapper.Map<CustomerBasketDto>(basket);

            return Ok(mappedBasket);
        }


        [HttpPost]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdateBasket(CustomerBasketDto basket)
        {
            var mappedBasket = _mapper.Map<CustomerBasket>(basket);

            var upadatedBasket = await _basketRepo.CreateOrUpdateBasket(mappedBasket);

            if(upadatedBasket == null) return BadRequest(new ApiErrorResponse(400, "Basket not created or updated"));

            return Ok(_mapper.Map<CustomerBasketDto>(upadatedBasket));


        }


        [HttpDelete]
        public async Task<bool> DeleteBasket(string basketId)
        {
            return await _basketRepo.DeleteBasketAsync(basketId);
        }

    }
}
