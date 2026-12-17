using AutoMapper;
using Ecommerce.Application.Common;
using Ecommerce.Application.Contracts;
using Ecommerce.Application.DTOs;
using Ecommerce.Domain.Contract;
using Ecommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper ) 
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }


        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();

            var data =mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);    
        }

        public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct = default)
        {
            var products = await unitOfWork.GetRepository< Product, int>().GetAllAsync(); 
            return Result<IReadOnlyList<ProductDto>>.Ok(mapper.Map<IReadOnlyList<ProductDto>>(products));
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var productstype = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return Result<IReadOnlyList<TypeDto>>.Ok(mapper.Map<IReadOnlyList<TypeDto>>(productstype));
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync (id,ct);

            if (product == null)

                return Result<ProductDto>.Fail(Error.NotFound(code: "product.NotFound", description: $"product With id {id} is NotFound"));

                return Result<ProductDto>.Ok(mapper.Map<ProductDto>(product));


        }
    }
}
