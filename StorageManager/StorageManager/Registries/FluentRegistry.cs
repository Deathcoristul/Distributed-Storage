using FluentScheduler;
using StorageManager.Jobs;

namespace StorageManager.Registries
{
    public class FluentRegistry : Registry
    {
        public FluentRegistry(WebApplication app) {
            Schedule(() => new HeartBeatJob(app))
                    .NonReentrant() // Only one instance of the job can run at a time
                    .ToRunOnceAt(DateTime.Now.AddSeconds(15))    // Delay startup for a while
                    .AndEvery(5).Seconds();
        }
    }
}
