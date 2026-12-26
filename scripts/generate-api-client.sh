#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

# Use the same NSwag build as the backend. Restore the backend first.
version=$(sed -n 's/.*Include="NSwag.MSBuild" Version="\([^"]*\)".*/\1/p' backend/WebApplication1.csproj)
tool="${NUGET_PACKAGES:-$HOME/.nuget/packages}/nswag.msbuild/$version/tools/Net80/dotnet-nswag.dll"
dotnet "$tool" run HM.nswag

# NSwag inserts indentation on empty lines in generated request methods.
client=Frontend/Services/Generated/ApiClient.cs
sed 's/^[[:blank:]]*$//' "$client" > "$client.tmp"
mv "$client.tmp" "$client"
