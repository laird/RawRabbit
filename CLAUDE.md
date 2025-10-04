# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Development Commands

### Building the Project
- `dotnet restore` - Restore NuGet packages for the entire solution
- `dotnet build` - Build the entire solution
- `dotnet build -c Release` - Build in Release configuration

### Building Individual Projects
- `dotnet msbuild "/t:Restore;Pack" /p:Configuration=Release` - Build and pack a specific project
- Navigate to individual project directories in `src/` to build specific components

### Running Tests
- `dotnet test -c Release -parallel none` - Run tests in Release mode without parallelization
- Navigate to test directories in `test/` to run specific test suites:
  - `test/RawRabbit.Tests/` - Core unit tests
  - `test/RawRabbit.IntegrationTests/` - Integration tests requiring RabbitMQ
  - `test/RawRabbit.PerformanceTest/` - Performance benchmarks
  - `test/RawRabbit.Enrichers.Polly.Tests/` - Polly enricher tests

### Packaging
- `powershell ./.build/Build.ps1` - Full build and packaging script (Windows)
- `powershell ./.build/Test.ps1` - Full test suite execution (Windows)

## Architecture Overview

RawRabbit is a modular .NET RabbitMQ client library with a middleware-based architecture:

### Core Components
- **Core Library** (`src/RawRabbit/`) - Base client functionality, channel management, configuration
- **Operations** (`src/RawRabbit.Operations.*`) - Specific messaging patterns:
  - `Publish` - Message publishing
  - `Subscribe` - Message subscription
  - `Request/Respond` - RPC-style communication
  - `Get` - Single message retrieval
  - `MessageSequence` - Sequential message handling
  - `StateMachine` - State machine operations
  - `Tools` - Utility operations

### Enrichers (Middleware/Plugins)
- **Serialization**: `Protobuf`, `MessagePack`, `ZeroFormatter`
- **Resilience**: `Polly` - Retry policies and circuit breakers
- **Context**: `MessageContext`, `HttpContext`, `GlobalExecutionId`
- **Queue Management**: `QueueSuffix`, `RetryLater`
- **Attributes**: Declarative configuration via attributes

### Dependency Injection Support
- `ServiceCollection` (Microsoft.Extensions.DependencyInjection)
- `Autofac`
- `Ninject`

### Key Architectural Patterns

1. **Middleware Pipeline** - Operations flow through a configurable pipeline of enrichers
2. **Plugin System** - Enrichers extend functionality without modifying core components
3. **Configuration-driven** - Behavior controlled via `RawRabbitOptions` and JSON configuration
4. **Multi-targeting** - Supports .NET Standard 1.5 and .NET Framework 4.5.1

### Configuration
- Default configuration file: `rawrabbit.json` (see `test/RawRabbit.Tests/rawrabbit.json` for reference)
- Configuration includes RabbitMQ connection settings, exchange/queue defaults, timeouts

### Sample Applications
- `sample/RawRabbit.AspNet.Sample/` - ASP.NET integration example
- `sample/RawRabbit.ConsoleApp.Sample/` - Console application example
- `sample/RawRabbit.Messages.Sample/` - Message contracts example

## Development Notes

- The project uses PowerShell build scripts in `.build/` directory for CI/CD
- Tests require RabbitMQ server running locally (integration tests)
- The solution supports both unit testing and integration testing scenarios
- Documentation is available in `docs/` directory using reStructuredText format

## Project Structure Logic

- `src/` - All source projects
- `test/` - All test projects
- `sample/` - Example applications
- `.build/` - Build automation scripts
- `docs/` - Documentation source files

The naming convention follows `RawRabbit.[Category].[SpecificFunction]` pattern for modular organization.