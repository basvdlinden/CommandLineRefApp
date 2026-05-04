using System.CommandLine;

namespace CommandLineRefApp.CommandLine.CommandFactory;

internal class FileReader (IFileReaderAction fileReaderCommand)
{
    public Command Compose()
    { 
        Command readCommand = new("read", "Reads a file and displays its content on the console.");

        Argument<FileInfo> fileArgument = new("file")
        {
            Description = "The file to read and display on the console.",
        };

        Option<bool> verboseOption = new("--verbose", "-v")
        {
            Description = "Show verbose logging.",
        };

        readCommand.Arguments.Add(fileArgument);
        readCommand.Options.Add(verboseOption);

        readCommand.SetAction((ParseResult parseResult, CancellationToken ct) =>
        {
            bool verbose = parseResult.GetValue(verboseOption);
            FileInfo file = parseResult.GetRequiredValue(fileArgument);
            return fileReaderCommand.ReadFile(file, verbose, ct);
        });
        return readCommand;
    }
}
