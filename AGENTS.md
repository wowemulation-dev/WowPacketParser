# AGENTS.md

Guidance for coding agents working in this repository. Follows the [agents.md](https://agents.md/) convention.

## Project Overview

WowPacketParser (WPP) is a .NET 9.0 console application that parses World of Warcraft network packet dumps (`.pkt` files) and converts them into SQL files and human-readable text output. It supports the TrinityCore project by generating database content for private server development.

## Setup

Requires the .NET 9.0 SDK.

```bash
dotnet restore
```

## Build

```bash
# Debug build
dotnet build --configuration Debug

# Release build
dotnet build --configuration Release
```

## Test

```bash
# Run all tests
dotnet test

# Filter a specific set
dotnet test --filter "FullyQualifiedName~WowPacketParser.Tests"
```

Tests use NUnit 4.2.2 with the .NET Test SDK. CI runs them on Windows, Linux, and macOS in both Debug and Release.

## Run

```bash
# Via dotnet run
dotnet run --project WowPacketParser/WowPacketParser.csproj -- [options] file.pkt

# Using a built binary
./WowPacketParser/bin/Debug/WowPacketParser.exe file.pkt
./WowPacketParser/bin/Release/WowPacketParser.exe file.pkt
```

## Project Layout

- `WowPacketParser/` — main console application
  - `Program.cs` — entry point with native library resolver
  - `Parsing/` — packet handlers organized by functionality
  - `Enums/` — game-related enumerations (opcodes, flags, types)
  - `Store/Objects/Hotfixes/` — hotfix data storage
  - `SQL/` — SQL generation using a builder pattern
  - `Misc/` — core utilities, configuration, infrastructure
  - `DBC/` — DBC/DB2 file readers
  - `Loading/` — packet file readers (`.pkt`, SQLite, other formats)
  - `Saving/` — multi-format packet writers
- `WowPacketParser.Proto/` — protocol buffer definitions for binary output
- `WowPacketParser.Tests/` — NUnit test suite
- Version-specific modules (`V1_13_2_31446`, `V2_4_3_8606`, ..., `V11_0_0_55666`, `BattleNet.V37165`, `Substructures`) — each contains parsers and update fields for its client build

## Architecture

The parser is modular. Each WoW client version has its own module. Modules are discovered via reflection and loaded based on the client build detected in the packet dump. Handlers register for specific opcodes using attributes such as `[Parser(Opcode.SMSG_UPDATE_OBJECT)]`.

Main configuration lives in `WowPacketParser/App.config`:

- `TargetedDatabase` — WoW expansion the SQL output targets
- `Filters` / `IgnoreFilters` — control which opcodes are parsed
- `DBEnabled` — enable database connectivity for enhanced output
- `DumpFormat` — output format (text, SQL, binary, etc.)

### Database Integration

WPP can optionally connect to:

- **World database** — TrinityCore world database for minimal update queries
- **WPP database** — internal database for names and metadata

SQL output adapts to the `TargetedDatabase` setting.

## Dependencies

- MySQL.Data 9.1.0 — database connectivity
- System.Data.SQLite.Core 1.0.119 — SQLite packet format support
- SSH.NET 2024.2.0 — database tunneling
- Sigil 5.0.0 — IL generation for dynamic parsing
- DBFileReaderLib — DBC/DB2 file reading

Native compression libraries are required at runtime.

## Supported WoW Versions

**Retail expansions**: Cataclysm 4.3.4.15595, Mists of Pandaria 5.3.0.16981–5.4.8.18291, Warlords of Draenor 6.0.2.19033, Legion 7.0.3.22248, Battle for Azeroth 8.0.1.27101, Shadowlands 9.0.1.36216, Dragonflight 10.0.0.46181, The War Within 11.0.0.55666.

**Classic progressions**: Classic 1.13.2.31446, Burning Crusade Classic 2.4.3.8606 / 2.5.1.38707, Wrath Classic 3.4.0.45166, Cataclysm Classic 4.4.0.54481, Mists of Pandaria Classic 5.5.0.61735.

**Specialized**: Battle.net integration (`V37165`), shared substructures.

## Conventions

- Target framework: .NET 9.0, C# latest language version, unsafe code enabled.
- Shared build properties live in `default.props`.
- Solution is compatible with Visual Studio 2017+ and SDK-style MSBuild.
- A multi-stage `Dockerfile` is provided (`mcr.microsoft.com/dotnet/sdk:9.0` for build, `mcr.microsoft.com/dotnet/runtime:9.0` for runtime).

## Limitations

- Database connectivity is optional and requires MySQL/MariaDB.
- DBC/DB2 support covers up to 10.0.2 data files.
- Large packet dumps may require significant RAM.
- Parsing is single-threaded by default (configurable).

## References

- [Public client builds](https://warcraft.wiki.gg/wiki/Public_client_builds) — WoW client build numbers by version. Use when updating `WowPacketParser/Enums/ClientVersionBuild.cs`.
- `docs/build-coverage.md` — which builds represent protocol/update field changes.
