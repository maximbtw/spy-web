using Quartz;

namespace Spy.WepApi.Jobs;

public static class DependencyInjectionExtensions
{
    public static void RegisterJobs(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            q.ScheduleJob<GameDeleterJob>(trigger => trigger
                .WithIdentity(nameof(GameDeleterJob))
                .StartNow()
                .WithSimpleSchedule(x => x.WithInterval(TimeSpan.FromMinutes(30)).RepeatForever())
            );
        });
        
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });
    }
}