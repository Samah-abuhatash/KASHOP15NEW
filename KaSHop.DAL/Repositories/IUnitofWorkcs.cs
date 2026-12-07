using KaSHop.DAL.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaSHop.DAL.Repositories
{
    public interface IUnitofWork
    {
        IGenericRepository<Category> Categories { get; }

        IGenericRepository<Product> Products { get; }

        Task<int> SaveChangeAsync(
            CancellationToken cancellationToken = default);
    }
}
