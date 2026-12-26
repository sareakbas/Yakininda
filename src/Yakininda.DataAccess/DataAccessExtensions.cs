using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Yakininda.DataAccess;

public static class DataAccessExtensions
{
    /// <summary>
    /// Veri erişim katmanını uygulamaya ekler.
    /// provider: "Sqlite" (geliştirme) veya "SqlServer" (MSSQL).
    /// </summary>
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string provider, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
                options.UseSqlServer(connectionString);
            else
                options.UseSqlite(connectionString);
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        return services;
    }
}
