using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Susin.Infrastructure.Data;
namespace Susin.Infrastructure
{
    public static class Dependancies
    {
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is missing. Set 'ConnectionStrings:DefaultConnection' " + "in user-secrets or the 'ConnectionStrings__DefaultConnection' environment variable.");
            }
            services.AddDbContext<ApplicationDBContext>(options => options.UseNpgsql(connectionString));
            return services;
        }
        public static IServiceCollection ConfigureAppHealthChecks(this IServiceCollection services)
        {
            services.AddHealthChecks().AddDbContextCheck<ApplicationDBContext>();
            return services;
        }
    }
}
