using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.DAL.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        // Create Entity
        Task CreateAsync(
            T entity,
            CancellationToken cancellationToken = default);

        // Update Entity
        void Update(T entity);

        // Remove Entity
        void Remove(T entity);

        // Get All Entities
        Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false,
            CancellationToken cancellationToken = default);

        // Get One Entity
        Task<T?> GetOneAsync(
            Expression<Func<T, bool>>? filter = null,
            List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false,
            CancellationToken cancellationToken = default);

        // Get Entity By ID
        Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}