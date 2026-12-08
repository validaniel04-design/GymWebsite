using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrchardCore.BackgroundTasks;

namespace GymWebsite.Module.Services;

[BackgroundTask(
    Schedule = "* * * * *",
    Description = "Walley Gym periodikus háttérfeladat (órarend- és bérlet-szinkronizáció demó)."
)]
public class DemoBackgroundTask : IBackgroundTask
{
    public Task DoWorkAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<DemoBackgroundTask>>();

        // A tananyag kérésének megfelelően: loggolunk egy hibaüzenetet a lefutás igazolására
        logger.LogError("Walley Gym DemoBackgroundTask sikeresen lefutott a háttérben: {Time}", DateTime.UtcNow);

        return Task.CompletedTask;
    }
}