using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat2.apis.Errors;
using Talabat2.apis.Helpers;
using Talabat2.Core.Repositories.Contract;
using Talabat2.Repository;
using Talabat2.Repository.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


// Repositories ( allow DI )
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<PictureUrlResolver>();
builder.Services.AddScoped<IBasketRepository, BasketRepository>();

// Add DbContext to the services
builder.Services.AddDbContext<StoreContext>(options =>
{ 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});


// ----- Redis (allow DI) -----
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var redisConnection = builder.Configuration.GetConnectionString("Redis");
    return ConnectionMultiplexer.Connect(redisConnection);  // IConnectionMultiplexer  --> (الاتصال الفعلي بسيرفر Redis)
}
    );



// ---------- API behavior (custom model validation error response) ----------
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = actionContext =>
    {
        var errors = actionContext.ModelState
            .Where(e => e.Value.Errors.Count > 0)
            .SelectMany(e => e.Value.Errors)
            .Select(e => e.ErrorMessage)
            .ToArray();

        return new BadRequestObjectResult(new ApiValidationErrorResponse
        {
            Errors = errors
        });
    };
});

// Add AutoMapper to the services
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfiles>());

//add swagger to the services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/errors/{0}");

// Auto-migrate on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    try
    {
        var dbContext = services.GetRequiredService<StoreContext>();
        await dbContext.Database.MigrateAsync();
        await StoreContextSeed.SeedAsync(dbContext); // seed the database with initial data if it is empty


    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger<Program>();
        logger.LogError(ex, "An error occurred while applying migrations");
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}




app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
