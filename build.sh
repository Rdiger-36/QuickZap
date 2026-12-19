#!/bin/sh
# Builds the plugin in a .NET SDK container (no local .NET needed).
# Output: dist/QuickZap_<version>/ (DLL + meta.json) and dist/QuickZap_<version>.zip
set -e
cd "$(dirname "$0")"
VERSION=$(sed -n 's:.*<AssemblyVersion>\(.*\)</AssemblyVersion>.*:\1:p' Jellyfin.Plugin.QuickZap/Jellyfin.Plugin.QuickZap.csproj)
docker run --rm -v "$PWD":/src -w /src mcr.microsoft.com/dotnet/sdk:10.0 \
  dotnet publish Jellyfin.Plugin.QuickZap/Jellyfin.Plugin.QuickZap.csproj -c Release -o /src/dist/publish
OUT="dist/QuickZap_$VERSION"
rm -rf "$OUT" "$OUT.zip"
mkdir -p "$OUT"
cp dist/publish/Jellyfin.Plugin.QuickZap.dll meta.json "$OUT/"
(cd "$OUT" && zip -q "../QuickZap_$VERSION.zip" Jellyfin.Plugin.QuickZap.dll meta.json)
ls -la "$OUT" "$OUT.zip"
