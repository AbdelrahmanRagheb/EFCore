
using EFCore.Entities;
using EFCore.Repositories;
using EFCore.Repositories.Interfaces;
using EFCore.Services;
using Microsoft.EntityFrameworkCore;

namespace EFCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                var connectonString = builder.Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectonString);
            });

            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<LinqQueryService>();
            builder.Services.AddScoped<InvoiceService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
