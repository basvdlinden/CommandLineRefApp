namespace CommandLineRefApp.CommandLine;

internal interface IFileReaderAction
{
    Task<int> ReadFile(FileInfo? file, bool verbose, CancellationToken cancellationToken);
}
