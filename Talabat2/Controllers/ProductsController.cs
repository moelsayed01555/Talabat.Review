using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat2.apis.DTOs;
using Talabat2.apis.Errors;
using Talabat2.apis.Helpers;
using Talabat2.Core.Entities;
using Talabat2.Core.Repositories.Contract;
using Talabat2.Core.Specifications;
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
        public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts([FromQuery] ProductSpecParams specParams)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(specParams);
            var products = await _productsRepo.GetAllWithSpecAsync(spec);
            if(products == null) return NotFound(new ApiErrorResponse(404, "No Products Found"));

            var mappedProducts = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);



            // count all items that match the criteria in the spec
            var countSpec = new ProductWithFiltersForCountSpecifications(specParams);
            var count = await _productsRepo.CountAsync(countSpec);

            return Ok(new Pagination<ProductToReturnDto>(specParams.PageIndex, specParams.PageSize, count, mappedProducts));
        }






        [HttpGet("{id}")] // api/products/1
        public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(id);
            var product = await _productsRepo.GetWithSpecAsync(spec);
            if (product == null) return NotFound(new ApiErrorResponse(404, "No Products Found"));
            if (product == null) return NotFound();

            var mappedProduct = _mapper.Map<Product, ProductToReturnDto>(product);

            return Ok(mappedProduct);
        }
    }
}
