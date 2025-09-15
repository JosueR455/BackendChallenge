using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Backend.Data;

namespace Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddDbContext<BackendContext>(options =>
            
                options.UseSqlServer(builder.Configuration.GetConnectionString("BackendContext") ?? throw new InvalidOperationException("Connection string 'BackendContext' not found.")));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(); //integrar swagger

            //PROBAR
            var proveedor = builder.Services.BuildServiceProvider();
            var configuration = proveedor.GetRequiredService<IConfiguration>();

            builder.Services.AddCors(opciones =>
            {
                var frontendURL = configuration.GetValue<string>("frontend_url"); //es http://localhost:5173

                opciones.AddDefaultPolicy(builder =>
                {
                    builder.WithOrigins(frontendURL).AllowAnyMethod().AllowAnyHeader();
                });
            });
            //PROBAR
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(); //Integrar swagger y solo disponible en el entorno de prueba
                app.UseSwaggerUI();
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseCors(); //PROBAR

            app.UseAuthorization();


            app.MapControllers();

            app.Run();

            
        }
    }
}
