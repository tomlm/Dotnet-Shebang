using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

if (args.Length == 0)
{
    Console.WriteLine("dotnet shebang [--register] [<script-path>]");
    return 0;
}

if (args[0] == "--register")
{
    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
    {
        // HKCU\Software\Classes\shebang\shell\open\command (default = expandable command)
        // Use ExpandString so %userprofile% expands when the command is used.
        // var command = "\"%userprofile%\\.dotnet\\tools\\dotnet-shebang.exe\" \"%1\" -- %*";
        // CreateKeyAndSetDefault(Registry.CurrentUser, @"Software\Classes\shebang\shell\open\command", RegistryValueKind.ExpandString, command);
        Register(Environment.ExpandEnvironmentVariables("%userprofile%\\.dotnet\\tools\\dotnet-shebang.exe"));
    }
    return 0;
}

var scriptPath = args.FirstOrDefault();
if (scriptPath == null)
{
    Console.WriteLine($"No argument");
    return -1;
}

if (!Path.IsPathFullyQualified(scriptPath))
    scriptPath = Path.Combine(Environment.CurrentDirectory, scriptPath);

if (!File.Exists(scriptPath))
{
    Console.WriteLine($"Error: Script file '{scriptPath}' does not exist.");
    return -1;
}

var text = File.ReadAllText(scriptPath);
// If shebang → run script
if (text.StartsWith("#!"))
    return RunShebang(scriptPath, args.Skip(1).ToArray());

// Otherwise → open in default editor
return OpenInDefaultEditor(scriptPath);

static int RunShebang(string file, string[] args)
{
    var psi = new ProcessStartInfo
    {
        FileName = "dotnet",
        UseShellExecute = false,
        RedirectStandardOutput = false,
        RedirectStandardError = false,
        RedirectStandardInput = false
    };

    psi.ArgumentList.Add(file);
    if (args.Any())
    {
        psi.ArgumentList.Add("--");
        foreach (var a in args)
            psi.ArgumentList.Add(a);
    }

    var proc = Process.Start(psi);
    proc.WaitForExit();
    return proc.ExitCode;
}

static int OpenInDefaultEditor(string file)
{
    try
    {
        var psi = new ProcessStartInfo
        {
            FileName = "OpenWith.exe",
            ArgumentList = { file },
            UseShellExecute = false
        };

        Process.Start(psi);
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine(ex);
        return 1;
    }
}

static void Register(string exePath)
{
    const string fileType = "DotnetShebang.Exec";

    // 1. assoc .cs=DotnetShebang.Exec
    using (var key = Registry.ClassesRoot.CreateSubKey(".cs"))
    {
        key.SetValue("", fileType, RegistryValueKind.String);
    }

    // 2. ftype DotnetShebang.Exec="C:\win32bin\dotnet-shebang.exe" "%1" %*
    using (var key = Registry.ClassesRoot.CreateSubKey(fileType + @"\shell\open\command"))
    {
        key.SetValue("", $"\"{exePath}\" \"%1\" %*", RegistryValueKind.String);
    }

    const string ext = ".CS";

    var current = Environment.GetEnvironmentVariable("PATHEXT", EnvironmentVariableTarget.User);
    if (current != null && current.Contains(ext, StringComparison.OrdinalIgnoreCase))
        return;
    var updated = current == null ? ext : current + ";" + ext;
    Environment.SetEnvironmentVariable("PATHEXT", updated, EnvironmentVariableTarget.User);
    Console.WriteLine(".cs registered as executable extension.");
}
