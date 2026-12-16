using AutoMapper;
using Talabat2.apis.DTOs;
using Talabat2.Core.Entities;

namespace Talabat2.apis.Helpers
{
    public class PictureUrlResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        private readonly IConfiguration _configuration;

        public PictureUrlResolver( IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                return _configuration["ApiBaseUrl"] + source.PictureUrl;
            }
            return null!;
        }
    }
}
