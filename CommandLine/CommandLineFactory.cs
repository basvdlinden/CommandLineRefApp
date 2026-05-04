using System.CommandLine;

namespace CommandLineRefApp.CommandLine;

internal class CommandLineFactory
{
    public static RootCommand Compose(
        IFileReaderAction fileReaderAction,
        IMessageAction messageActionBig,
        IMessageAction messageActionSmall)
    {
        var fileReader = new CommandFactory.FileReader(fileReaderAction);
        var message = new CommandFactory.Message(messageActionBig, messageActionSmall);

        return new("Sample app for System.CommandLine")
        {
            fileReader.Compose(),
            message.Compose(),
            new DiagramDirective()  // Allow [diagram] directive in the command line
        };
    }
}
