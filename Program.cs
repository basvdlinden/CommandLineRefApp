using CommandLineRefApp.CommandLine;
using System.CommandLine;
using CommandLineRefApp.Action;

namespace CommandLineRefApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true; // allow graceful shutdown
            cts.Cancel();
        };

        RootCommand rootCommand = CommandLineFactory.Compose(
            new DisplayFile(),
            new DisplayMessageBig(),
            new DisplayMessageSmall());

        ParseResult parseResult = rootCommand.Parse(args);

        int returnCode = await parseResult.InvokeAsync(null, cts.Token);

        if (cts.IsCancellationRequested)
        {
            Console.Error.WriteLine("Operation was cancelled.");
        }

        return returnCode;
    }

}