namespace Talabat2.apis.DTOs
{
            public class ProductToReturnDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public string? Description { get; set; }
            public string PictureUrl { get; set; } = null!;
            public decimal Price { get; set; }
            public int ProductBrandId { get; set; }
            public string ProductBrand { get; set; } = null!;          // Note it is from type string not ProductBrand type because we want to return only the name of the brand not the whole entity
            public int ProductCategoryId { get; set; }
            public string ProductCategory { get; set; } = null!;
        }
}
