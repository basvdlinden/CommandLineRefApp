using System.CommandLine;

namespace CommandLineRefApp.CommandLine;

internal class CommandLineFactory
{
    public static RootCommand Compose(
        IFileReaderAction fileRederCommand,
        IMessageAction messageCommandBig,
        IMessageAction messageCommandSmall)
    {
        var fileReader = new CommandFactory.FileReader(fileRederCommand);
        var message = new CommandFactory.Message(messageCommandBig, messageCommandSmall);

        return new("Sample app for System.CommandLine")
        {
            fileReader.Compose(),
            message.Compose(),
            new DiagramDirective()  // Allow [diagram] directive in the command line
        };
    }
}
