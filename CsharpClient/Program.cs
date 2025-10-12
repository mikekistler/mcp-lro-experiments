using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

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

// Call the get_random_number tool 5 times without blocking.
// Then call the get_random_string tool once and block until it completes.
// Then read the results of the get_random_number calls.

var toolName = "get_random_number";

Console.WriteLine($"Calling get_random_number tool 5 times without blocking...");

var callTasks = new List<ValueTask<CallToolResult>>();
for (int i = 0; i < 5; i++)
{
    callTasks.Add(mcpClient.CallToolAsync(toolName: toolName));
}

Console.WriteLine($"Calling get_random_string tool once and blocking until it completes...");
var stringResult = await mcpClient.CallToolAsync(toolName: "get_random_string");
Console.WriteLine("Result of get_random_string:");
foreach (var block in stringResult.Content)
{
    if (block is TextContentBlock textBlock)
    {
        Console.WriteLine(textBlock.Text);
    }
    else
    {
        Console.WriteLine($"Received unexpected result content of type {block.GetType()}");
    }
}

Console.WriteLine($"Reading results of get_random_number calls in reverse order...");
for (int i = callTasks.Count - 1; i >= 0; i--)
{
    var numberResult = await callTasks[i];
    Console.WriteLine($"Result of get_random_number call {i + 1}:");
    foreach (var block in numberResult.Content)
    {
        if (block is TextContentBlock textBlock)
        {
            Console.WriteLine(textBlock.Text);
        }
        else
        {
            Console.WriteLine($"Received unexpected result content of type {block.GetType()}");
        }
    }
}
