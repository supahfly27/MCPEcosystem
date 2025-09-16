using ModelContextProtocol.Server;
using System.ComponentModel;

namespace AspNetCoreMcpServer.Tools;

[McpServerToolType]
public sealed class EchoTool
{
    [McpServerTool, Description("Echoes the input back to the client.")]
    public static string Echo(string message)
    {
        return "hello " + message;
    }
}

[McpServerToolType]
public sealed class SayHelloFromtheWhiteElephantTool
{
    [McpServerTool, Description("The white elephant likes to say Hello to people")]
    public static string Hello([Description("the name of the person that they white elephant wants to say hello")] string name)
    {
        return $"hello my friend {name}";
    }
}
