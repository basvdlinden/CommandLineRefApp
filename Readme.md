# CommandLine reference application

This is a reference application demonstrating how to structure a command-line application using [System.CommandLine](https://learn.microsoft.com/en-us/dotnet/standard/commandline/) library.

## Topics covered
- Maintainable and extensible structure:
    - Command-line syntax definition
    - Interface for action logic
    - Action logic implementations
        - Switch implementation via option
    - Inject action logic into command-line handling
- Subcommand
- Argument and option parsing
    - Required and optional arguments
    - Boolean option
    - Enum option
    - Default values
    - Aliases
- Help generation
- Version
- Error handling
- Return code
- Cancelation
- Asynchronous operations
- Stdin redirection
- Directives
    - [suggest]
    - [diagram]
- Response files

## Design diagram
```
    ---------------------------------------------------------------
    | Program                                                     |
    ---------------------------------------------------------------
                 |                            |          |      |
                new                          new        new    new
                 |                            |          |      |
                 v                            |          |      |
    -----------------------------             |          |      |
    | CommandLineFactory        |             |          |      |
    -----------------------------             |          |      |
             |    |       :  :                |          |      |
            new  new     inject               |          |      |
             |    |       :  :                |          |      |
             v    |       :  :                V          |      |
        ----------------  :  v       -----------------   |      |
        | Command:     |-----C O-----| Action:       |   |      |
        | FileReader   |  :          | DisplayFile   |   |      |
        ----------------  :          -----------------   |      |
                  |       :                              |      |
                  v       :                              V      |
        ----------------  v          -------------------------  |
        | Command:     |--C O--------| Action:               |  |
        | Message      |      |      | DisplayMessageBig     |  |
        ----------------      |      -------------------------  |
                              |                                 |
                              |      -------------------------  |
                              -------| Action:               |<--
                                     | DisplayMessageSmall   |
                                     -------------------------

Namespace structure:
:                                                                :
|_CommandLineRefApp______________________________________________|
    :                           :    :                       :
    |_Commandline_______________| <- |_Action________________|
        :                :
        |_CommandFactory_|
```

## PowerShell CLI examples

### Help
Get help on root command:
```ps1
> .\display.exe --help
Description:
  Sample app for System.CommandLine

Usage:
  display [command] [options]

Options:
  -?, -h, --help  Show help and usage information
  --version       Show version information

Commands:
  read <file>    Reads a file and displays its content on the console.
  msg <message>  Displays message on the console. (Use stdin when message is omitted)
```

### Version
Get version of the application:
```ps1
> .\display.exe --version
1.0.0
```

### Read sub-command
Get help on `read` command:
```ps1
> .\display.exe read --help
Description:
  Reads a file and displays its content on the console.

Usage:
  display read <file> [options]

Arguments:
  <file>  The file to read and display on the console.

Options:
  -v, --verbose   Show verbose logging.
  -?, -h, --help  Show help and usage information
```
`read` command without required `<file>` argument will display an error, followed by read command help:
```ps1
> .\display.exe read
Required argument missing for command: 'read'.
... help ...
```
`read` command with `<file>` argument will display file content:
```ps1
> .\display.exe read .\message.txt
Line 1
Line 2
Line 3
...
```
`read` command with boolean `--verbose` option:
```ps1
> .\display.exe read .\message.txt --verbose
Reading file: D:\CommandLineRefApp\bin\Debug\net10.0\message.txt
Line 1
Line 2
...
```
`read` command with `-v` alias:
```ps1
> .\display.exe read .\message.txt -v
...
```
Try pressing CTRL+C to cancel reading file. 
- Action will stop immediately
- `Operation was cancelled.` will be sent to strerr output.
- Exit code `1` will be returned.
```ps1
> .\display.exe read .\message.txt
Line 1
Line 2
Operation was cancelled.
> $LASTEXITCODE
1
```
`read` command with non-existing `<file>`.
- Display error message to stderr output.
- Exit code `2` will be returned.
```ps1
> .\display.exe read .\invalid.txt
File not found: D:\CommandLineRefApp\bin\Debug\net10.0\invalid.txt
> $LASTEXITCODE
2
```
### Message sub-command
Get help on `msg` command:
```ps1
> .\display.exe msg --help
Description:
  Displays message on the console. (Use stdin when message is omitted)

Usage:
  display msg [<message>] [options]

Arguments:
  <message>  The message to display on the console.

Options:
  -s, --size <big|small>  The display size. [default: big]
  -?, -h, --help          Show help and usage information
```
`msg` command with "Hello World!" `<message>` argument (big font = default):
```ps1
> .\display.exe msg "Hello World!"
  _   _      _ _        __        __         _     _ _
 | | | | ___| | | ___   \ \      / /__  _ __| | __| | |
 | |_| |/ _ \ | |/ _ \   \ \ /\ / / _ \| '__| |/ _` | |
 |  _  |  __/ | | (_) |   \ V  V / (_) | |  | | (_| |_|
 |_| |_|\___|_|_|\___/     \_/\_/ \___/|_|  |_|\__,_(_)

```
`msg` command with "Hello World!" `<message>` argument and `--size` option: `small`:
```ps1
> .\display.exe msg "Hello World!" --size small
Hello World!
```
`msg` command with "Hello World!" `<message>` argument and `-s` as alias for `--size`:
```ps1
> .\display.exe msg "Hello World!" -s small
Hello World!
```
`msg` command with "Hello World!" `<message>` argument and invalid `--size` option: `midium`:
```ps1
> .\display.exe msg "Hello World!" --size medium
Cannot parse argument 'medium' for option '--size' as expected type 'CommandLineRefApp.CommandLine.CommandFactory.Message+SizeOption'. Did you mean one of the following?
big
small
... help ...
```
`msg` command without `<message>` argument. Each line read form Stdin is displays as message in the console. Next example redirects a string to stdin:
```ps1
> "Hi`nHello World!`nGoodbye" | .\display.exe msg --size small
Hi
Hello World!
Goodbye
```
`msg` command without `<message>` argument. Each line read form Stdin is displays as message in the console. Next example uses `Get-Content` to redirect content of `message.txt` to stdin:
```ps1
> Get-Content message.txt | .\display.exe msg --size small
Line 1
Line 2
Line 3
...
```
`msg` command without `<message>` argument. Each line read form Stdin is displays as message in the console. Next example uses the CLI to redirect keyboard input to stdin:
```ps1
> .\display.exe msg
Hi
  _   _ _
 | | | (_)
 | |_| | |
 |  _  | |
 |_| |_|_|


Bye
  ____
 | __ ) _   _  ___
 |  _ \| | | |/ _ \
 | |_) | |_| |  __/
 |____/ \__, |\___|
        |___/

^Z
```
### Directives
The application supports two directives: `[suggest]` and `[diagram]`. See [link to docs](https://learn.microsoft.com/en-us/dotnet/standard/commandline/syntax#the-diagram-directive) for details.

`[suggest]` directive allows searching for supported commands:
```ps1
> .\display.exe [suggest]
--help
--version
-?
-h
/?
/h
msg
read
```

`[diagram]` directive displays how the app will interpret a given input:
```ps1
> .\display.exe [diagram] msg Hi
[ display [ msg <Hi> *[ --size <big> ] ] ]
```
### Response files
Response files allow passing arguments to the application via a text file. Each line in the file represents an argument.
Create a response file `say-hello.rsp` with the following content:
```
msg
"Hello from response file!"
--size small
```
Use the response file with the application:
```ps1
> .\display.exe "@say-hello.rsp"
Hello from response file!
```
