using Quartz;

namespace Spy.WepApi.Jobs;

public static class DependencyInjectionExtensions
{
    public static void RegisterJobs(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            q.ScheduleJob<GameRoomUpdaterJob>(trigger => trigger
                .WithIdentity(nameof(GameRoomUpdaterJob))
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInSeconds(1).RepeatForever())
            );
        });
        
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });
    }
}