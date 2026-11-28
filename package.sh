#!/bin/bash
# Builds self-contained downloads (no .NET needed by players) into dist/.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")" && pwd)"
DIST="$ROOT/dist"
NAME="Legend of Zelda"
# shortcut: MonoGame 3.8.2 content builder is x86_64-only, so build under Rosetta; drop once on MonoGame 3.8.4+
export DOTNET_ROOT="$HOME/.dotnet-x64" PATH="$HOME/.dotnet-x64:$PATH"

rm -rf "$DIST" && mkdir -p "$DIST"
cd "$ROOT/FiveGuysFixed"
for r in osx-arm64 win-x64; do
  arch -x86_64 dotnet publish -c Release -r "$r" --self-contained -p:DebugType=None -o "$DIST/$r"
done

# Mac: wrap in a .app bundle
APP="$DIST/$NAME.app"
mkdir -p "$APP/Contents/Resources"
mv "$DIST/osx-arm64" "$APP/Contents/MacOS"
# MonoGame reads assets from Resources/Content in a .app; Game1 reads RoomDirectory.xml next to the exe, so link both
mv "$APP/Contents/MacOS/Content" "$APP/Contents/Resources/Content"
ln -s ../Resources/Content "$APP/Contents/MacOS/Content"
ICONSET="$DIST/icon.iconset"; mkdir -p "$ICONSET"
for s in 16 32 128 256 512; do sips -s format png -z $s $s Icon.bmp --out "$ICONSET/icon_${s}x${s}.png" >/dev/null; done
iconutil -c icns "$ICONSET" -o "$APP/Contents/Resources/AppIcon.icns" && rm -rf "$ICONSET"
cat > "$APP/Contents/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>CFBundleName</key><string>$NAME</string>
  <key>CFBundleDisplayName</key><string>$NAME</string>
  <key>CFBundleIdentifier</key><string>com.fiveguys.zelda</string>
  <key>CFBundleExecutable</key><string>FiveGuysFixed</string>
  <key>CFBundleIconFile</key><string>AppIcon</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>1.0</string>
  <key>CFBundleVersion</key><string>1</string>
  <key>LSMinimumSystemVersion</key><string>11.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict></plist>
EOF
codesign --force --deep -s - "$APP"  # ad-hoc signature: required for arm64, not a notarized Apple signature

cd "$DIST"
ditto -c -k --keepParent "$NAME.app" "Zelda-macOS-AppleSilicon.zip"
mv win-x64 "$NAME" && ditto -c -k --keepParent "$NAME" "Zelda-Windows.zip" && mv "$NAME" win-x64
ls -lh "$DIST"/*.zip
