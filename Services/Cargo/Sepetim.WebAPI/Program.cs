using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Sepetim.Business.Abstract;
using Sepetim.Business.Concrete;
using Sepetim.DataAccess.Abstract;
using Sepetim.DataAccess.Concrete;
using Sepetim.DataAccess.EntityFramework;
using Sepetim.Entity.Concrete;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        //builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        //    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        //    {
        //        options.Authority = builder.Configuration["IdentityServerURL"];
        //        options.Audience = "ResourceCatalog";
        //        options.RequireHttpsMetadata = false;
        //    });


        builder.Services.AddDbContext<CargoContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<ICargoCompanyDal, EfCargoCompanyDal>();
        builder.Services.AddScoped<ICargoCompanyService, CargoCompanyManager>();

        builder.Services.AddScoped<ICargoCustomerDal, EfCargoCustomerDal>();
        builder.Services.AddScoped<ICargoCustomerService, CargoCustomerManager>();

        builder.Services.AddScoped<ICargoDetailDal, EfCargoDetailDal>();
        builder.Services.AddScoped<ICargoDetailService, CargoDetailManager>();

        builder.Services.AddScoped<ICargoOperationDal, EfCargoOperationDal>();
        builder.Services.AddScoped<ICargoOperationService, CargoOperationManager>();




        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}