#!/bin/bash
# shortcut: MonoGame 3.8.2 content tools are x86_64-only, so run under Rosetta; drop this once MonoGame is upgraded to 3.8.4+
export DOTNET_ROOT="$HOME/.dotnet-x64" PATH="$HOME/.dotnet-x64:$PATH"
cd "$(dirname "$0")/FiveGuysFixed" && arch -x86_64 dotnet run
