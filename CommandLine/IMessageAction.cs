namespace CommandLineRefApp.CommandLine;

internal interface IMessageAction
{
    Task<int> DisplayMessage(TextReader messageReader, CancellationToken cancellationToken);
}
