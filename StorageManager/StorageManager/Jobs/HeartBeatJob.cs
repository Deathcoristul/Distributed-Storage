using FluentScheduler;
using StorageManager.Contexts;
using StorageManager.Models;

namespace StorageManager.Jobs;

public class HeartBeatJob : IJob
{
    public HeartBeatJob(WebApplication app)
    {
        App = app;
    }

    public WebApplication App { get; }

    public void Execute()
    {
        using IServiceScope scope = App.Services.CreateScope();
        StorageDbContext db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();

        HttpClient _httpClient = new HttpClient();

        foreach (StorageNode node in db.StorageNodes)
        {
            try
            {
                string url = $"http://{node.IPAddress}:{node.Port}/storage/heartbeat";
                HttpResponseMessage result = _httpClient.GetAsync(url).Result;
                node.IsAlive = result.IsSuccessStatusCode;
            }
            catch
            {
                node.IsAlive = false;
            }
            db.StorageNodes.Update(node);
            db.SaveChanges();
        }
    }
}
