using Microsoft.EntityFrameworkCore;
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

// Add DbContext to the services
builder.Services.AddDbContext<StoreContext>(options =>
{ 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});

// Add AutoMapper to the services
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfiles>());

//add swagger to the services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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

app.UseStatusCodePagesWithReExecute("/errors/{0}");


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
