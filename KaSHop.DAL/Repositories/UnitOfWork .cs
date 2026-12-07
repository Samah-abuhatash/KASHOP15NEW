using KaSHop.DAL.Data;
using KaSHop.DAL.models;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.DAL.Repositories
{
    public class UnitOfWork : IUnitofWork
    {
        // ============================================
        // Private Fields
        // ============================================

        private readonly ApplicationDbContext _context;

        private IGenericRepository<Category>? _categories;
        private IGenericRepository<Product>? _products;

        // ============================================
        // Constructor - Dependency Injection
        // ============================================

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // Categories Repository
        // ============================================

        public IGenericRepository<Category> Categories
        {
            get
            {
                if (_categories is null)
                {
                    _categories =
                        new GenericRepository<Category>(_context);
                }

                return _categories;
            }
        }

        // ============================================
        // Products Repository
        // ============================================

        public IGenericRepository<Product> Products
        {
            get
            {
                if (_products is null)
                {
                    _products =
                        new GenericRepository<Product>(_context);
                }

                return _products;
            }
        }

        // ============================================
        // Save All Changes
        // ============================================

        public async Task<int> SaveChangeAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }
    }
}