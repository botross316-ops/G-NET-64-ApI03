using Ecommerce.Application.Contracts;
using Ecommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application
{
    public static class ApplicationServicesRegistration
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(x => { }, typeof(ApplicationServicesRegistration).Assembly);
            services.AddScoped<IProductService,ProductService>();
            return services;

        }
    }
}
