using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
// `Serilog` resolves to MMP.Herald.Serilog via the global alias in GlobalUsings.cs.
namespace Boilerplate.Api.Configurations;

public static class LoggingSetup
{
    public static IHostBuilder UseLoggingSetup(this IHostBuilder host, IConfiguration configuration)
    {
        host.UseSerilog((_, _, lc) =>
        {
            lc.ReadFrom.Configuration(configuration);
        });

        return host;
    }

}