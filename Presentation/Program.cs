using Application.Interfaces;
using Application.Mappings;
using Application.Services;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Presentation.Middleware;

namespace Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            
            #region DefaultConnection
            builder.Services.AddDbContext<ApplicationDbContext>(options => 
                    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionStrings")));
            #endregion
            
            #region Add Services
            builder.Services.AddScoped<IProductService, ProductService>();
            #endregion
            
            #region Add Repositories
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            #endregion
            
            // Configure AutoMapper with proper error handling
            try
            {
                builder.Services.AddAutoMapper(typeof(MappingProfile));
            }
            catch (Exception ex)
            {
                // Log the error during startup
                var logger = builder.Services.BuildServiceProvider().GetService<ILogger<Program>>();
                logger?.LogError(ex, "Failed to configure AutoMapper: {Message}", ex.Message);
                throw; // Re-throw to prevent application from starting with invalid configuration
            }
            
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Add global exception handling middleware
            app.UseMiddleware<ExceptionHandlingMiddleware>();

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
}
