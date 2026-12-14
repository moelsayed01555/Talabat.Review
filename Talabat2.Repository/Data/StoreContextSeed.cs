using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Talabat2.Core.Entities;

namespace Talabat2.Repository.Data
{
    public class StoreContextSeed 
    {
        public static async Task SeedAsync(StoreContext context)
        {
            // Seed the database with initial data of productbrand if it is empty
            if (!context.ProductBrands.Any())
            {
                var brandsData = File.ReadAllText("../Talabat2.Repository/Data/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                foreach (var brand in brands!)
                {
                    context.ProductBrands.Add(brand);
                }
                await context.SaveChangesAsync();
            }


            // Seed  the database with initial data of productcategory if it is empty
            if (!context.ProductCategories.Any())
            {
                var categoriesData = File.ReadAllText("../Talabat2.Repository/Data/DataSeed/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);
                foreach (var category in categories!)
                {
                    context.ProductCategories.Add(category);
                }
                await context.SaveChangesAsync();
            }


            // Seed the database with initial data of product if it is empty
            if (!context.Products.Any())
            {
                var productsData = File.ReadAllText("../Talabat2.Repository/Data/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                foreach (var product in products!)
                {
                    context.Products.Add(product);
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
