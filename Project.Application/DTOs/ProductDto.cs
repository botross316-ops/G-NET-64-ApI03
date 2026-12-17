using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.DTOs
{
    public class ProductDto
    {

        public int  Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;

        public string PicturaUrl { get; set; } = default!;
        public decimal Price { get; set; } = default!;

        public string ProductBrand { get; set; }

       
        public string ProductType { get; set; }
         
    }
}
