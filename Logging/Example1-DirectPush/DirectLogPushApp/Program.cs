using Serilog;
using Serilog.Sinks.Loki;
using Serilog.Sinks.Loki.Labels;

namespace DirectLogPushApp;

class Program
{
    static async Task Main(string[] args)
    {
        // Configure Serilog with Loki and Console sinks
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithProperty("Application", "DirectLogPushApp")
            .Enrich.WithProperty("Environment", "Development")
            .WriteTo.Console()
            .WriteTo.LokiHttp(
                serverUrl: "http://localhost:3100")
            .CreateLogger();

        try
        {
            Log.Information("Application started - Direct Log Push to Loki");
            
            // Generate some sample logs
            for (int i = 0; i < 20; i++)
            {
                Log.Debug("Debug message #{Counter} - This is a debug level log", i);
                Log.Information("Processing item #{Counter} - This is an info level log", i);
                
                if (i % 5 == 0)
                {
                    Log.Warning("Warning message #{Counter} - This is a warning level log", i);
                }
                
                if (i % 10 == 0)
                {
                    try
                    {
                        throw new InvalidOperationException($"Simulated exception at iteration {i}");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Error occurred at iteration #{Counter}", i);
                    }
                }
                
                await Task.Delay(1000); // Wait 1 second between logs
            }
            
            Log.Information("Application completed successfully");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application failed with a fatal error");
        }
        finally
        {
            // Ensure all logs are flushed before application exits
            await Log.CloseAndFlushAsync();
        }
    }
}
