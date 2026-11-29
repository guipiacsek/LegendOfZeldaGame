#!/bin/bash
# Runs the game from source (uses the .NET 8 SDK installed in ~/.dotnet).
export DOTNET_ROOT="$HOME/.dotnet" PATH="$HOME/.dotnet:$PATH"
cd "$(dirname "$0")/FiveGuysFixed" && dotnet run
