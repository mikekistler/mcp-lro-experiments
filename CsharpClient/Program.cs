using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using System.Diagnostics;
using System.Linq;

// var endpoint = Environment.GetEnvironmentVariable("ENDPOINT") ?? "http://localhost:3001";

// var clientTransport = new HttpClientTransport(new()
// {
//     Endpoint = new Uri(endpoint),
//     TransportMode = HttpTransportMode.StreamableHttp,
// });

var clientTransport = new StdioClientTransport(new ()
{
    Command = "dotnet",
    Arguments = new[] { "run" },
    WorkingDirectory = "../StdioServer",
    Name = "StdioServer"
});

McpClientOptions options = new()
{
    ClientInfo = new()
    {
        Name = "CSharpClient",
        Version = "1.0.0"
    }
};

await using var mcpClient = await McpClient.CreateAsync(clientTransport, options);

var tools = await mcpClient.ListToolsAsync();
foreach (var tool in tools)
{
    Console.WriteLine($"Connected to server with tools: {tool.Name}");
}

// Call the get_random_number tool and print the result and duration of the call

Console.WriteLine($"Calling get_random_number");

var stopwatch = Stopwatch.StartNew();
var numberResult = await mcpClient.CallToolAsync(toolName: "get_random_number");
stopwatch.Stop();

Console.Write($"Result of get_random_number call: ");
var textBlock = numberResult.Content.OfType<TextContentBlock>().First();
Console.WriteLine(textBlock.Text);

Console.WriteLine($"get_random_number call completed in {stopwatch.ElapsedMilliseconds / 1000.0} s");
