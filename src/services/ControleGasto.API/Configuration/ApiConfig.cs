using ControleGasto.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace ControleGasto.API.Configuration
{
    public static class ApiConfig
    {
        public static IServiceCollection AddApiConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers();

            services.AddDbContext<DataContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

            return services;
        }

        public static WebApplication UseApiConfiguration(this WebApplication app)
        {
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            return app;
        }
    }
}
