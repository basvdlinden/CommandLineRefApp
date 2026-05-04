using System.CommandLine;

namespace CommandLineRefApp.CommandLine.CommandFactory;

internal class Message(IMessageAction messageActionBig, IMessageAction messageActionSmall)
{
    private enum SizeOption
    {
        big,
        small
    }

    public Command Compose()
    {
        Command messageCommand = new("msg", "Displays message on the console. (Use stdin when message is omitted)");

        Argument<string> messageArgument = new("message")
        {
            Description = "The message to display on the console.",
            Arity = ArgumentArity.ZeroOrOne
        };

        Option<SizeOption> sizeOption = new("--size", "-s")
        {
            Description = "The display size.",
            DefaultValueFactory = _ => SizeOption.big
        };

        messageCommand.Arguments.Add(messageArgument);
        messageCommand.Options.Add(sizeOption);

        messageCommand.SetAction((ParseResult parseResult, CancellationToken ct) =>
        {
            var size = parseResult.GetValue(sizeOption);

            TextReader messageReader = parseResult.GetValue(messageArgument) switch
            {
                null => Console.In,
                string msg => new StringReader(msg)
            };

            var messageAction = size switch
            { 
                SizeOption.big => messageActionBig,
                SizeOption.small => messageActionSmall,
                _ => throw new NotSupportedException($"Size option '{size}' is not supported.")
            };

            return messageAction.DisplayMessage(messageReader, ct);
        });

        return messageCommand;
    }
}
