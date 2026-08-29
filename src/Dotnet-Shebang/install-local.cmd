dotnet tool uninstall -g Dotnet-Shebang
dotnet pack -c Debug
dotnet tool install -g Dotnet-Shebang --source nupkg