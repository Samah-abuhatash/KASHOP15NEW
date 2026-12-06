using KaSHop.DAL.Data;
using KaSHop.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KaSHop.pl.Extensions
{
    public static class DataAccessRegistration
    {
        public static IServiceCollection AddDataAccessLayer(
            this IServiceCollection service, IConfiguration config)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            service.AddHttpContextAccessor();

            service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return service;
        }
    }
}
