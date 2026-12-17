using Ecommerce.Domain.Common;
using Ecommerce.Domain.Contract;
using Ecommerce.Domain.Entities.Products;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure.DataSeeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext,ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAysnc(CancellationToken ct)
        {
            try
            {
                var PendingMigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (PendingMigration.Any())
                    await dbContext.Database.MigrateAsync(ct);
                //C:\Users\DELL\source\repos\project Apl 2\project Apl\bin\Debug\net9.0\DataDeed/product.json

                var SeedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeeding");

                await SeedIfEmptyAsync<ProductBrand, int>(SeedRoot, FileName: "brands.Json",ct);
                await SeedIfEmptyAsync< ProductType, int>(SeedRoot, FileName: "types.Json", ct);
                await SeedIfEmptyAsync< Product, int>(SeedRoot, FileName: "products.Json", ct);

                int result= await dbContext.SaveChangesAsync(ct);

                if(result >0)
                {
                    logger.LogInformation(message: $"{result} Rows Added ");

                }
                else
                    logger.LogInformation(message: "Database Already Seeded ");

            }
            catch (Exception)
            {

                throw;
            }
        }
        private async Task SeedIfEmptyAsync<T,TKay>(string rooPath,string FileName,CancellationToken ct) where T: BaseEntity<TKay>
        {
            if(!await dbContext.Set<T>().AnyAsync()) return;
            var FilePath = Path.Combine(rooPath, FileName);

            if (!File.Exists(FilePath))
            {
                logger.LogWarning(message: $"File {FileName}  is not Exists");
                return;
            }

           using var fileStream=File.OpenRead(FilePath);

            var option = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };


            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, option,ct);
            if (items?.Any() ?? false)
            {
                dbContext.Set<T>().AddRange(items);
            }
            

         
        }
    }
}
