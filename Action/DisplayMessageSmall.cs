using CommandLineRefApp.CommandLine;

namespace CommandLineRefApp.Action;

internal class DisplayMessageSmall : IMessageAction
{
    public async Task<int> DisplayMessage(TextReader messageReader, CancellationToken cancellationToken)
    {
        while (true)
        {
            await Task.Delay(100, cancellationToken); // Throws if cancelled

            string? line = await messageReader.ReadLineAsync(cancellationToken); // Throws if cancelled
            if (line == null)
            {
                break;
            }
            Console.WriteLine(line);
        }
        return 0;
    }
}
