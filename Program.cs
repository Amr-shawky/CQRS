
using CQRS.Domain.Entities;
using CQRS.Domain.Interfaces;
using CQRS.Features.Products.Createproduct.Endpoints;
using CQRS.Features.Products.GetAllProducts.Endpoints;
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

            app.MapGet("api/category", async (IBaseRepository<Category> categoryrepo) =>
            {
                return categoryrepo.GetAll();
            });
            app.MapGetAllEndpoint();
            app.MapCreateProductEndpoint();

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.Run();
        }
    }
}
