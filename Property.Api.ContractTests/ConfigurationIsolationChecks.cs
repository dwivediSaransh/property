using System.Net;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Property.Api;

public static class ConfigurationIsolationChecks
{
    public static async Task<int> RunAsync()
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var tempRoot = Path.Combine(Path.GetTempPath(), "property-config-isolation-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);
        try
        {
            var appsettings = """
            {
              "Kestrel": {
                "Endpoints": {
                  "Http": { "Url": "http://0.0.0.0:9999" },
                  "Https": { "Url": "https://example.invalid:9998" }
                }
              },
              "urls": "http://0.0.0.0:9997",
              "ASPNETCORE_URLS": "http://0.0.0.0:9996"
            }
            """;
            await File.WriteAllTextAsync(Path.Combine(tempRoot, "appsettings.json"), appsettings);

            Environment.SetEnvironmentVariable("ASPNETCORE_URLS", "http://0.0.0.0:9996");
            Environment.SetEnvironmentVariable("ASPNETCORE_CONTENTROOT", tempRoot);
            try
            {
                var args = new[]
                {
                    "--contentRoot", tempRoot,
                    "--Kestrel:Endpoints:Http:Url", "http://0.0.0.0:9995",
                    "--urls", "http://0.0.0.0:9994",
                };

                var app = PropertyApplication.Build(args, "http://127.0.0.1:0");
                await app.StartAsync();
                try
                {
                    var addresses = app.Services.GetRequiredService<IServer>().Features
                        .Get<IServerAddressesFeature>()!.Addresses.ToArray();
                    Check(addresses.Length == 1, "poisoned config yields single listener");
                    var address = addresses[0];
                    Check(!string.IsNullOrWhiteSpace(address), "listener address is non-empty");

                    var uri = new Uri(address);
                    Check(uri.Scheme == "http", "listener uses http scheme");
                    Check(IPAddress.TryParse(uri.Host, out var ip) && IPAddress.IsLoopback(ip),
                          "listener host is numeric loopback: " + uri.Host);
                    Check(uri.Port > 0 && uri.Port < 65536, "listener port is a real ephemeral port");

                    using var client = new HttpClient { BaseAddress = new Uri(address) };
                    using var response = await client.GetAsync("/property/foundation");
                    Check(response.StatusCode == HttpStatusCode.OK, "safe public response under poisoned config");
                    var body = await response.Content.ReadAsStringAsync();
                    Check(body.Contains("status", StringComparison.OrdinalIgnoreCase) || body.Length > 0,
                          "public response body is non-empty");
                }
                finally
                {
                    await app.StopAsync();
                    await app.DisposeAsync();
                }
            }
            finally
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_URLS", null);
                Environment.SetEnvironmentVariable("ASPNETCORE_CONTENTROOT", null);
            }
        }
        finally
        {
            try { Directory.Delete(tempRoot, recursive: true); } catch { }
        }

        return checks;
    }
}