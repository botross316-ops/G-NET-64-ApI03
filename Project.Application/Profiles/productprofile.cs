using AutoMapper;
using Ecommerce.Application.DTOs;
using Ecommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Profiles
{
    public class Productprofile: Profile
    {


        public Productprofile() 
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType,  TypeDto>();
            CreateMap<Product,  ProductDto>()

                .ForMember(dest=>dest.ProductBrand,opt=>opt.MapFrom(src=>src.ProductBrand.Name ))
                .ForMember(dest => dest. ProductType, opt => opt.MapFrom(src => src. ProductType.Name));


        }
    }
}
