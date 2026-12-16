using Application;
using Application.Interfaces;
using Infrastructure.Postgres.Repositories;
using Infrastructure.Postgres.Scaffolding;
using Infrastructure.PostGres.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.PostGres;

public static class InfrastructurePostgresExtensions
{
    public static IServiceCollection AddDataSourceAndRepositories(this IServiceCollection services, string? findingEncryptionKey)
    {
        services.AddSingleton(new FindingDetailsEncryption(findingEncryptionKey));
        services.AddDbContext<AppDbContext>((provider, options) => options.UseNpgsql(
            provider.GetRequiredService<IOptionsMonitor<AppOptions>>().CurrentValue.DbConnectionString));

        // here you can register your application repositories, for example:
        // services.AddScoped<IMyRepository, MyRepository>();
        
        
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAuditLogReader, AuditLogReader>();
        
        services.AddScoped<IUserLinkRepository, UserLinkRepository>();

        services.AddScoped<IFindingRepository, FindingRepository>();
        services.AddScoped<IImageRepository, ImageRepository>();
        
        services.AddScoped<Seeder>();

        return services;
    }
}
