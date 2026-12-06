using KaSHop.BLL.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace KaSHop.BLL.Extensions
{
    public static class BusinessLoginRegistration
    {
        public static IServiceCollection AddBusinessLogicLayer(
            this IServiceCollection service)
        {
            service.AddScoped<ICategoryService, CategoryService>();
            service.AddScoped<IFileService, FileService>();
            service.AddScoped<IProductService, ProductService>();
            //service.AddScoped<ISeedData, RoleSeedData>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddTransient<IEmailService, EmailService>();
            service.AddScoped<ITokenService, TokenService>();

            return service;
        }
    }
}