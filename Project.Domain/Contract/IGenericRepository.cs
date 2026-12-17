using Ecommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Contract
{
    public interface IGenericRepository<TEntity,TKey> where TEntity :BaseEntity<TKey>
    {
        void Add(TEntity entity);

        void Update(TEntity entity);
        void Remove(TEntity entity);

        Task<TEntity?>GetByIdAsync(TKey id,CancellationToken ct = default); 

        Task<IReadOnlyList<TEntity>>GetAllAsync(bool asNoTracking = false, CancellationToken ct = default);


    }
}
