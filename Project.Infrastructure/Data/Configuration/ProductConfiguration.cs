using Ecommerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure.Data.Configuration
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(x=>x.ProductBrand).WithMany().HasForeignKey(x=>x.BrandId);

            builder.HasOne(x => x.ProductType).WithMany().HasForeignKey(x => x.TypeId);

            builder.Property(x => x.Price).HasColumnType(typeName: "decimal(18,2)");
            builder.Property(x => x.Name).HasMaxLength(maxLength: 100);
            builder.Property(x => x.Description).HasMaxLength(maxLength: 500);
            builder.Property(x => x.PicturaUrl).HasMaxLength(maxLength: 200);



        }
    }
}
