using KaSHop.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : class
    {
        // ============================================
        // Dependency Injection
        // ============================================

        private readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // ============================================
        // CREATE - إضافة عنصر
        // ============================================

        public async Task CreateAsync(
            T entity,
            CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        // ============================================
        // UPDATE - تعديل عنصر
        // ============================================

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        // ============================================
        // REMOVE - حذف عنصر
        // ============================================

        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        // ============================================
        // GET ALL - جلب جميع العناصر
        // ============================================

        public async Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = BuildQuery(includes, tracked);

            // Apply Filter
            if (filter is not null)
                query = query.Where(filter);

            return await query.ToListAsync(cancellationToken);
        }

        // ============================================
        // GET ONE - جلب عنصر واحد
        // ============================================

        public async Task<T?> GetOneAsync(
            Expression<Func<T, bool>>? filter = null,
            List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false,
            CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = BuildQuery(includes, tracked);

            // Apply Filter
            if (filter is not null)
                query = query.Where(filter);

            return await query.FirstOrDefaultAsync(
                cancellationToken);
        }

        // ============================================
        // GET BY ID - جلب عنصر حسب المعرف
        // ============================================

        public async Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(
                new object[] { id },
                cancellationToken);
        }

        // ============================================
        // BUILD QUERY - بناء الاستعلام المشترك
        // ============================================

        private IQueryable<T> BuildQuery(
            List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false)
        {
            IQueryable<T> query = _dbSet;

            // Disable Tracking
            if (!tracked)
                query = query.AsNoTracking();

            // Include Related Entities
            if (includes is not null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query;
        }
    }
}