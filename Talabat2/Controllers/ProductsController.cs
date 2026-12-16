using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat2.apis.DTOs;
using Talabat2.Core.Entities;
using Talabat2.Core.Repositories.Contract;
using Talabat2.Core.Specifications.Product_Specs;

namespace Talabat2.apis.Controllers
{ 
    public class ProductsController  : BaseApiController
    {
        private readonly IGenericRepository<Product> _productsRepo;
        private readonly IMapper _mapper;

        public ProductsController( IGenericRepository<Product> productsRepo , IMapper mapper)
        {
            _productsRepo = productsRepo;
            _mapper = mapper;
        }




        [HttpGet] // api/products
        public async Task<ActionResult<IReadOnlyList<ProductToReturnDto>>> GetProducts()
        {
            var spec = new ProductWithBrandAndCategorySpecifications();
            var products = await _productsRepo.GetAllWithSpecAsync(spec);

            var mappedProducts = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);

            return Ok(mappedProducts);
        }






        [HttpGet("{id}")] // api/products/1
        public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(id);
            var product = await _productsRepo.GetWithSpecAsync(spec);
            if (product == null) return NotFound();

            var mappedProduct = _mapper.Map<Product, ProductToReturnDto>(product);

            return Ok(mappedProduct);
        }
    }
}
