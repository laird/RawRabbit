# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Overview

RawRabbit is a modern .NET framework for communication over RabbitMQ. It features a modular design with middleware-oriented architecture that makes the client highly customizable while providing sensible defaults for topology, routing and more.

## Build and Test Commands

### Build
```bash
# Build all projects
dotnet build

# Build with packaging (PowerShell)
powershell .build/Build.ps1

# Build specific project
dotnet build src/RawRabbit/RawRabbit.csproj
```

### Test
```bash
# Run all tests (PowerShell)
powershell .build/Test.ps1

# Run all tests with dotnet
dotnet test

# Run specific test project
dotnet test test/RawRabbit.Tests/RawRabbit.Tests.csproj

# Run tests without parallelization (recommended for integration tests)
dotnet test -c Release --no-build --no-restore -- xunit.parallelizeTestCollections=false
```

## Architecture Overview

### Core Structure
- **src/RawRabbit**: Core library containing the main `IBusClient` interface and implementation
- **src/RawRabbit.Operations.***: Operation-specific packages (Subscribe, Publish, Request/Response, StateMachine)
- **src/RawRabbit.Enrichers.***: Enricher packages for extending functionality (Polly, Protobuf, MessagePack, RetryLater, etc.)
- **src/RawRabbit.DependencyInjection.***: Integration packages for various DI containers (Autofac, Ninject, ServiceCollection)

### Key Concepts
- **Middleware Pipeline**: RawRabbit uses a pipe-based middleware architecture where each operation flows through a series of middleware components
- **IPipeContext**: Context object that flows through the middleware pipeline, allowing modification of behavior
- **Configuration**: Uses `RawRabbitOptions` and `RawRabbitConfiguration` for client setup
- **Message Handlers**: Support for Ack/Nack/Reject/Retry as first-class citizens in message handling

### Target Frameworks
- Supports both .NET Standard 1.5 and .NET Framework 4.5.1
- Core dependency on RabbitMQ.Client 5.0.1 and Newtonsoft.Json 10.0.1

## Common Development Patterns

### Client Creation
```csharp
// Simple client
var client = RawRabbitFactory.CreateSingleton();

// Configured client with options
var client = RawRabbitFactory.CreateSingleton(new RawRabbitOptions
{
    ClientConfiguration = configuration,
    Plugins = p => p.UsePolly().UseProtobuf(),
    DependencyInjection = ioc => ioc.AddSingleton<IService, CustomService>()
});
```

### Message Operations
- **Publish/Subscribe**: Basic message publishing and subscription with strong typing
- **Request/Response**: RPC implementation using direct reply-to feature
- **Acknowledgements**: Built-in support for Ack, Nack, Reject, and delayed Retry
- **Context Customization**: Modify topology, routing, and behavior per-call using IPipeContext

## Test Infrastructure
- Unit tests in `test/RawRabbit.Tests`
- Integration tests in `test/RawRabbit.IntegrationTests` (require RabbitMQ instance)
- Performance tests in `test/RawRabbit.PerformanceTest`
- Enricher-specific tests in respective test projects