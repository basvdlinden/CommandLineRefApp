using CommandLineRefApp.CommandLine;
using Figgle.Fonts;

namespace CommandLineRefApp.Action;

internal class DisplayMessageBig : IMessageAction
{
    public async Task<int> DisplayMessage(TextReader messageReader, CancellationToken cancellationToken)
    {
        while(true)
        {
            await Task.Delay(100, cancellationToken); // Throws if cancelled

            string? line = await messageReader.ReadLineAsync(cancellationToken); // Throws if cancelled
            if (line == null)
            {
                break;
            }
            string renderedLine = FiggleFonts.Standard.Render(line);
            Console.WriteLine(renderedLine);
        }
        return 0;
    }
}
