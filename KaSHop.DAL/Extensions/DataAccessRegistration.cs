using KaSHop.DAL.Data;
using KaSHop.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KaSHop.pl.Extensions
{
    public static class DataAccessRegistration
    {
        public static IServiceCollection AddDataAccessLayer(
            this IServiceCollection service,
            IConfiguration config)
        {
            // Database Context Configuration
            service.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    config.GetConnectionString("DefaultConnection")));

            // HTTP Context Accessor
            service.AddHttpContextAccessor();

            // Generic Repository Registration
            service.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            // Unit of Work Registration
            service.AddScoped<IUnitofWork, UnitOfWork>();

            return service;
        }
    }
}