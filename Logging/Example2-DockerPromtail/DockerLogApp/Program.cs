using Serilog;
using Serilog.Formatting.Compact;

namespace DockerLogApp;

class Program
{
    static async Task Main(string[] args)
    {
        // Configure Serilog to write JSON formatted logs to console
        // Promtail will collect these logs from Docker stdout
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithProperty("Application", "DockerLogApp")
            .Enrich.WithProperty("Environment", "Docker")
            .WriteTo.Console(new CompactJsonFormatter())
            .CreateLogger();

        try
        {
            Log.Information("Application started - Logs will be collected by Promtail from Docker stdout");
            
            // Run continuously, generating logs every few seconds
            var counter = 0;
            while (true)
            {
                counter++;
                
                Log.Debug("Debug message #{Counter} from Docker container", counter);
                Log.Information("Processing item #{Counter} in Docker container", counter);
                
                if (counter % 5 == 0)
                {
                    Log.Warning("Warning message #{Counter} - Memory usage check", counter);
                }
                
                if (counter % 10 == 0)
                {
                    try
                    {
                        // Simulate an error
                        throw new InvalidOperationException($"Simulated exception at iteration {counter}");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Error occurred at iteration #{Counter}", counter);
                    }
                }
                
                if (counter % 15 == 0)
                {
                    Log.Information("Health check passed at iteration #{Counter}", counter);
                }
                
                await Task.Delay(2000); // Wait 2 seconds between logs
            }
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application failed with a fatal error");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
