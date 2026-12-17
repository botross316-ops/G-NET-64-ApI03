using Ecommerce.Application.Common;
using Ecommerce.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList< BrandDto>>> GetAllBrandAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList< TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);

        Task<Result<ProductDto>>GetProductByIdAsync(int id, CancellationToken ct=default);
    }
}