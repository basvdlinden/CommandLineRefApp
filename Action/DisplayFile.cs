using CommandLineRefApp.CommandLine;

namespace CommandLineRefApp.Action;

internal class DisplayFile : IFileReaderAction
{
    public async Task<int> ReadFile(FileInfo? file, bool verbose, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            Console.Error.WriteLine("No file option was provided.");
            return 1;
        }

        if (!file.Exists)
        {
            Console.Error.WriteLine($"File not found: {file.FullName}");
            return 2;
        }

        if (verbose)
        {
            Console.WriteLine($"Reading file: {file.FullName}");
        }

        return await ReadAndDisplayFile(file.FullName, cancellationToken);
    }

    private static async Task<int> ReadAndDisplayFile(string fileName, CancellationToken cancellationToken)
    {
        await foreach (string line in File.ReadLinesAsync(fileName, cancellationToken))  // Throws if cancelled
        {
            await Task.Delay(100, cancellationToken); // Throws if cancelled
            Console.WriteLine(line);
        }
        return 0;
    }
}
