
using CQRS.Domain.Entities;
using CQRS.Domain.Interfaces;
using CQRS.Features.Categories.CreateCategory.Endpoints;
using CQRS.Features.Categories.GetAllCategories.Endpoints;
using CQRS.Features.Products.Createproduct.Endpoints;
using CQRS.Features.Products.GetAllProduct.Endpoints;
using CQRS.Features.Products.GetProductById.Endpoints;
using CQRS.Infrastructure;
using CQRS.Infrastructure.Repositories;
using CQRS.Infrastructure.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ApplicationDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), sqlOptions =>{  });
            });

            builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddMediatR(typeof(Program).Assembly);

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.MapGetAllProductsEndpoint();
            app.MapCreateProductEndpoint();
            app.MapGetAllCategoriesEndpoint();
            app.MapCreateCategoryEndpoint();
            app.MapGetProductByIdEndpoint();
            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.Run();
        }
    }
}
