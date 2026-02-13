# Riivolution ISO Builder - macOS Native Build

This is a native macOS port of Asu's Riivolution ISO Builder, migrated from .NET Framework to modern .NET 8.

## What Changed

### Cross-Platform Updates
- ✅ Migrated from .NET Framework 4.7.2 to .NET 8
- ✅ Removed Windows-specific dependencies (System.Windows.Forms, WindowsAPICodePack)
- ✅ Replaced file dialogs with console input
- ✅ Replaced Windows command-line tools (xcopy, cmd.exe) with cross-platform .NET methods
- ✅ Updated file paths to use cross-platform Path.Combine()
- ✅ Made wit tool path configurable for system-installed wit

### Platform Support
- macOS (Apple Silicon and Intel)
- Linux (can be built with `dotnet publish -r linux-x64`)
- Windows (can be built with `dotnet publish -r win-x64`)

## Prerequisites

**wit (Wiimms ISO Tools)** - Required for ISO manipulation

Install via Homebrew:
```bash
brew install wit
```

Or download from: https://wit.wiimm.de/

## Available Builds

Three native macOS builds are available in the `out/` directory:

1. **out/osx-arm64/** - Apple Silicon (M1/M2/M3/M4)
2. **out/osx-x64/** - Intel processors
3. **out/universal/** - Universal binary (works on both)

All builds are self-contained and include the .NET runtime.

## Usage

The command-line interface remains the same:

```bash
./out/universal/RiivolutionIsoBuilder <ISO Path> <XML Path> <Output Path> [options]
```

### Interactive Mode
```bash
./out/universal/RiivolutionIsoBuilder
```
You'll be prompted to enter:
1. Path to ISO/WBFS file
2. Path to Riivolution XML file
3. Output path for patched ROM

### Command-Line Arguments
```bash
./out/universal/RiivolutionIsoBuilder input.iso riivolution.xml output.iso [options]
```

### Options
- `--silent` - Minimal console output
- `--always-single-choice` - Auto-enable single-choice options
- `--never-single-choice` - Disable single-choice options by default
- `--title-id <TitleID>` - Change the TitleID (use dots for unchanged chars)
- `--game-name <name>` - Change the game name
- `--keep-extracted-iso` - Don't delete temporary files
- `--ignore-warnings` - Proceed despite warnings
- `--ignore-errors` - Proceed despite errors (use carefully!)
- `--help` or `-h` - Show help

### Examples

```bash
# Patch a ROM with automatic options
./out/universal/RiivolutionIsoBuilder game.iso mod.xml patched.iso --always-single-choice

# Change TitleID and game name
./out/universal/RiivolutionIsoBuilder game.iso mod.xml patched.iso --title-id "...M01" --game-name "My Modded Game"

# Silent mode with warnings ignored
./out/universal/RiivolutionIsoBuilder game.iso mod.xml patched.iso --silent --ignore-warnings
```

## Building from Source

### Requirements
- .NET 8 SDK or later
- wit (Wiimms ISO Tools)

### Build Commands

```bash
# Restore dependencies
dotnet restore

# Build for development
dotnet build -c Release

# Publish for macOS ARM64
dotnet publish RiivolutionIsoBuilder/RiivolutionIsoBuilder.csproj \
  -c Release -r osx-arm64 --self-contained -o out/osx-arm64

# Publish for macOS Intel
dotnet publish RiivolutionIsoBuilder/RiivolutionIsoBuilder.csproj \
  -c Release -r osx-x64 --self-contained -o out/osx-x64

# Create universal binary
cp -r out/osx-arm64 out/universal
lipo -create out/osx-x64/RiivolutionIsoBuilder \
             out/osx-arm64/RiivolutionIsoBuilder \
     -output out/universal/RiivolutionIsoBuilder
chmod +x out/universal/RiivolutionIsoBuilder
```

### Build for Other Platforms

```bash
# Linux
dotnet publish -c Release -r linux-x64 --self-contained -o out/linux-x64

# Windows
dotnet publish -c Release -r win-x64 --self-contained -o out/win-x64
```

## Known Limitations

1. **wit Dependency**: The tool requires wit (Wiimms ISO Tools) to be installed and accessible in your PATH or at `/usr/local/bin/wit`

2. **No GUI**: The Windows file dialogs have been replaced with console input prompts

3. **Path Separators**: The tool now uses cross-platform path handling, which should work with both forward slashes (/) and backslashes (\\) in XML files

## Credits

- Original Tool: Asu's Riivolution ISO Builder
- macOS Port: Migrated to .NET 8 for cross-platform compatibility
- wit Tool: Wiimms ISO Tools (https://wit.wiimm.de/)

## License

See the LICENCE file in the root directory.
