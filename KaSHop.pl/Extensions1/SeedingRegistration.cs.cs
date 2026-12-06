using KaSHop.pl.Utils;

namespace KaSHop.pl.Extensions1
{
    public static class SeedingRegistration
    {
        public static async Task SeedDataAsync(
            this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var seeders =
                    scope.ServiceProvider.GetServices<ISeedData>();

                foreach (var seeder in seeders)
                {
                    await seeder.DataSeed();
                }
            }
        }
    }
}
