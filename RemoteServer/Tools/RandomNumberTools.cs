using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    private static int delayInSeconds = 0;

    [McpServerTool]
    [Description("Sets the delay in seconds for simulating long-running operations.")]
    public string SetDelay(
        [Description("Delay in seconds")] int delayInSeconds)
    {
        RandomNumberTools.delayInSeconds = delayInSeconds;
        return $"Delay set to {delayInSeconds} seconds";
    }

    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        // Add a delay to simulate a long-running operation
        System.Threading.Thread.Sleep(delayInSeconds * 1000);
        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Generates a random string of the specified length.")]
    public async Task<string> GetRandomString(
        RequestContext<CallToolRequestParams> context,
        [Description("Length of the random string")] int length = 10)
    {
        // Server decides to disconnect the stream and switch to polling
        await context.EnablePollingAsync(retryInterval: TimeSpan.FromSeconds(delayInSeconds));

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var randomString = new char[length];
        for (int i = 0; i < length; i++)
        {
            randomString[i] = chars[Random.Shared.Next(chars.Length)];
        }
        // No delay. We want the tool to complete quickly after switching to polling.
        // to test whether the client respects the retry interval.

        // Now test how it works when a tool takes a little longer to complete.
        await Task.Delay((delayInSeconds+5) * 1000);
        return new string(randomString);
    }
}
