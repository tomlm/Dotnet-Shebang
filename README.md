# Dotnet-Shebang

`Dotnet-Shebang` lets a single-file C# script run directly on Windows as a script.

It is intended for projectless `.cs` files whose first line is one of:

- `#!/usr/bin/dotnet`
- `#!/usr/bin/env dotnet`

When a file starts with one of those shebangs, the tool launches it with `dotnet.exe` and forwards any script arguments.

## Install

Install as a global .NET tool:

`dotnet tool install --global dotnet-shebang`

## Register `.cs` files on Windows

To make Windows open `.cs` files through this tool, run:

`dotnet shebang --register`

## Write a script

Example `hello.cs`:

```csharp
#!/usr/bin/env dotnet
var greeting = args.FirstOrDefault() ?? "World";
Console.WriteLine($"Hello {greeting}!");
```

## Run a script

Run the tool and pass the script path:

```hello.cs```

To pass arguments to the script, separate tool arguments from script arguments with `--`:

`Dotnet-Shebang hello.cs -- one two three`

The script receives `one`, `two`, and `three` in `args`.

## Typical Windows workflow

1. Install the tool.
2. Run `Dotnet-Shebang --register` once.
3. Create a `.cs` file with a supported shebang on the first non-empty line.
4. Launch the file directly from Windows, or invoke `Dotnet-Shebang <script-path>` manually.

## Notes

- The tool currently registers `.cs` file handling only on Windows.
- If the target file does not exist, the tool prints an error.
- If the first non-empty line is not a supported shebang, the tool refuses to run the file.
