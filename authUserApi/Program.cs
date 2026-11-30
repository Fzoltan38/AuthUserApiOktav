
using authUserApi.Models;
using authUserApi.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace authUserApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //AuthuserContext DI listába
            builder.Services.AddDbContext<AuthuserContext>(options =>
            options.UseMySQL(builder.Configuration.GetConnectionString("Mysql"))
            );

            //PasswordHasher DI listába
            builder.Services.AddScoped<PasswordHasher>();

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //CORS: az AuthFrontend (böngésző) elérhesse az API-t
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseCors("Frontend");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
