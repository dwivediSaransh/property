using System.Net;
using System.Net.Sockets;
using System.Text;

public static class MalformedHttpChecks
{
    public static async Task<int> RunAsync(string address, CancellationToken cancellationToken = default)
    {
        int checks = 0;
        void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            checks++;
            Console.WriteLine($"PASS {label}");
        }

        var uri = new Uri(address);
        var host = uri.Host;
        var port = uri.Port;

        // Helper: send raw bytes, read bounded response, ensure no private sentinel disclosure.
        static async Task<(int statusCode, string body)> SendRawAsync(
            string host, int port, byte[] payload, TimeSpan timeout, CancellationToken ct)
        {
            using var client = new TcpClient();
            client.ReceiveTimeout = (int)timeout.TotalMilliseconds;
            client.SendTimeout = (int)timeout.TotalMilliseconds;
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            connectCts.CancelAfter(timeout);
            await client.ConnectAsync(host, port, connectCts.Token);
            using var stream = client.GetStream();
            await stream.WriteAsync(payload, connectCts.Token);
            await stream.FlushAsync(connectCts.Token);
            var buffer = new byte[4096];
            using var readCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            readCts.CancelAfter(timeout);
            int read;
            try
            {
                read = await stream.ReadAsync(buffer, readCts.Token);
            }
            catch (OperationCanceledException) { read = 0; }
            catch (IOException) { read = 0; }
            var text = Encoding.Latin1.GetString(buffer, 0, read);
            // parse status code if present
            int status = 0;
            var firstLine = text.Split('\n', 2)[0];
            var parts = firstLine.Split(' ', 3);
            if (parts.Length >= 2 && int.TryParse(parts[1], out var code)) status = code;
            return (status, text);
        }

        static bool NoPrivateSentinels(string body) =>
            !body.Contains("Exception", StringComparison.OrdinalIgnoreCase) &&
            !body.Contains("StackTrace", StringComparison.OrdinalIgnoreCase) &&
            !body.Contains("services/property-api", StringComparison.OrdinalIgnoreCase) &&
            !body.Contains("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase);

        // Malformed fixtures (small fixed byte budgets).
        var fixtures = new (string Label, byte[] Payload)[]
        {
            ("invalid request line", Encoding.ASCII.GetBytes("GARBAGE /property/foundation HTTP/1.1\r\nHost: 127.0.0.1\r\n\r\n")),
            ("missing host header", Encoding.ASCII.GetBytes("GET /property/foundation HTTP/1.1\r\n\r\n")),
            ("smuggling-like CL/TE", Encoding.ASCII.GetBytes("GET /property/foundation HTTP/1.1\r\nHost: 127.0.0.1\r\nContent-Length: 5\r\nTransfer-Encoding: chunked\r\n\r\nhello")),
            ("oversized header line", Encoding.ASCII.GetBytes("GET /property/foundation HTTP/1.1\r\nHost: 127.0.0.1\r\nX-Bad: " + new string('A', 2048) + "\r\n\r\n")),
            ("null byte in request line", Encoding.ASCII.GetBytes("GET /prop\0erty/foundation HTTP/1.1\r\nHost: 127.0.0.1\r\n\r\n")),
            ("http/0.9 bare", Encoding.ASCII.GetBytes("GET /property/foundation\r\n")),
        };

        var timeout = TimeSpan.FromSeconds(5);

        foreach (var (label, payload) in fixtures)
        {
            try
            {
                var (status, body) = await SendRawAsync(host, port, payload, timeout, cancellationToken);
                // Accept explicit rejection (4xx) or closed connection (status 0) as safe.
                Check(status == 0 || (status >= 400 && status < 500) || status == 505,
                      "malformed fixture safely rejected or closed: " + label);
                Check(NoPrivateSentinels(body), "malformed fixture no private sentinel disclosure: " + label);
            }
            catch (Exception ex)
            {
                // Connection closed/reset is acceptable; ensure no sentinel disclosure.
                Check(!ex.Message.Contains("services/property-api", StringComparison.OrdinalIgnoreCase),
                      "malformed fixture exception reveals no source path: " + label);
            }
        }

        // Valid HTTP metadata still succeeds after malformed attempts.
        using (var client = new HttpClient { BaseAddress = new Uri(address) })
        {
            using var resp = await client.GetAsync("/property/foundation");
            Check(resp.StatusCode == HttpStatusCode.OK, "valid HTTP metadata succeeds after malformed attempts");
        }

        return checks;
    }
}
