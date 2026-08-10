/*
namespace SGDS.Server.Infrastructure.Persistence.Seeders;

using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


public sealed class DatabaseSeederHostedService 
    : IHostedService
{

    private readonly IServiceProvider _serviceProvider;


    public DatabaseSeederHostedService(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }



    public async Task StartAsync(
        CancellationToken cancellationToken)
    {

        using var scope =
            _serviceProvider.CreateScope();


        var seeder =
            scope.ServiceProvider
                .GetRequiredService<DatabaseSeeder>();


        await seeder.SeedAsync();

    }



    public Task StopAsync(
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

*/