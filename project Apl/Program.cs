
using Ecommerce.Apl.Extensions;
using Ecommerce.Application;
using Ecommerce.Domain.Contract;
using Ecommerce.Infrastructure;
using System.Threading.Tasks;

namespace Ecommerce.Apl
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddInfrastructureService(builder.Configuration);

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();

            builder.Services.AddApplicationServices();

            var app = builder.Build();

             await app.SeedAndMigrateDataAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            //app.UseStaticFiles(new StaticFileOptions
            //{
            //    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
            //        Path.Combine(builder.Environment.ContentRootPath, "Files")),
            //    RequestPath = "/Files"
            //});

            app.MapControllers();

            app.Run();
        }
    }
}
