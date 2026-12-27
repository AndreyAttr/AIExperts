using AIExperts.BC.StageConfiguration.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIExperts.BC.StageConfiguration;

public static class StageConfigurationRegistration
{
    public static void AddStageConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StageConfigurationDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("StageConfiguration"),
            sql => sql.MigrationsHistoryTable("__EFMigrationsHistory_StageConfiguration", "dbo")));
    }
}
