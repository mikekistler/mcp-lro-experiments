using System.ComponentModel;
using ModelContextProtocol.Server;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        // Add a delay to simulate a long-running operation
        // Get the delay from environment variable
        var delayStr = Environment.GetEnvironmentVariable("DELAY");
        if (int.TryParse(delayStr, out int delay))
        {
            System.Threading.Thread.Sleep(delay * 60 * 1000);
        }
        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Generates a random string of the specified length.")]
    public string GetRandomString(
        [Description("Length of the random string")] int length = 10)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var randomString = new char[length];
        for (int i = 0; i < length; i++)
        {
            randomString[i] = chars[Random.Shared.Next(chars.Length)];
        }
        // Add a delay to simulate a long-running operation
        // System.Threading.Thread.Sleep(30*60*1000);
        return new string(randomString);
    }
}
