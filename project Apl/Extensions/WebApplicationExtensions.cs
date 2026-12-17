using Ecommerce.Domain.Contract;

namespace Ecommerce.Apl.Extensions
{
    public static class WebApplicationExtensions
    {

        public static async Task<WebApplication> SeedAndMigrateDataAsync(this WebApplication app)
        {


            using var Scope = app.Services.CreateScope();

            var Seeder = Scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>(serviceKey: " Catalog");

            await Seeder.SeedDataAysnc();
            return app;


        }
    }
}
