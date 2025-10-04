# Phase 4: Code Compatibility

## Objective
Fix breaking changes, modernize code, and ensure full .NET 9 compatibility

## Tasks

### 1. Remove Legacy Conditional Compilation
- Remove all `#if NET451` / `#if NETSTANDARD1_5` directives
- Consolidate code paths to .NET 9 only
- Clean up legacy workarounds

### 2. Fix Polly API Breaking Changes
**Major Changes Required**:
- Replace `Policy.Handle<>()` with `ResilienceStrategy`
- Update circuit breaker patterns
- Migrate retry policies
- Update timeout policies

**Files to Update**:
- `src/RawRabbit.Enrichers.Polly/`
- All classes using Polly policies

### 3. Handle RabbitMQ.Client API Changes
**Potential Changes**:
- Connection factory initialization
- Channel creation patterns
- Event handling updates
- Topology declaration changes

### 4. Enable and Fix Nullable Reference Types
**.NET 9 enables nullable reference types by default**:
- Add `<Nullable>enable</Nullable>` to all projects
- Fix nullable warnings throughout codebase
- Add appropriate null checks
- Update API contracts with nullable annotations

### 5. Update Build Scripts
**PowerShell Scripts in `.build/`**:
- Update for .NET 9 CLI
- Fix any deprecated dotnet commands
- Update version detection logic

### 6. Modernize Code Patterns
- Use pattern matching improvements
- Implement new C# language features where beneficial
- Update async/await patterns
- Remove obsolete API usage

## Expected Code Changes

### Polly Migration Example
**Before (Polly 5.x)**:
```csharp
var retryPolicy = Policy
    .Handle<RabbitMqClientException>()
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
        onRetry: (outcome, timespan, retryCount, context) =>
        {
            Logger.LogWarning($"Retry {retryCount} after {timespan}ms");
        });

await retryPolicy.ExecuteAsync(async () =>
{
    await client.PublishAsync(message);
});
```

**After (Polly 8.x)**:
```csharp
var resilienceStrategy = new ResilienceStrategyBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromSeconds(1),
        BackoffType = DelayBackoffType.Exponential,
        OnRetry = args =>
        {
            Logger.LogWarning($"Retry {args.AttemptNumber} after {args.Duration}");
            return ValueTask.CompletedTask;
        }
    })
    .Build();

await resilienceStrategy.ExecuteAsync(async token =>
{
    await client.PublishAsync(message, token);
}, CancellationToken.None);
```

### Nullable Reference Types
**Add to all project files**:
```xml
<PropertyGroup>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <WarningsAsErrors />
    <WarningsNotAsErrors>CS8600;CS8601;CS8602;CS8603;CS8604</WarningsNotAsErrors>
</PropertyGroup>
```

### RabbitMQ.Client Updates
**Connection Creation**:
```csharp
// May need updates based on v7 API changes
var factory = new ConnectionFactory
{
    HostName = configuration.HostName,
    Port = configuration.Port,
    UserName = configuration.UserName,
    Password = configuration.Password,
    VirtualHost = configuration.VirtualHost
};
```

## Success Criteria
- [ ] All conditional compilation removed
- [ ] Polly 8.x patterns implemented correctly
- [ ] RabbitMQ.Client v7 working properly
- [ ] Nullable reference types enabled with no warnings
- [ ] Build scripts updated and working
- [ ] All code compiles without warnings
- [ ] Modern C# patterns implemented where appropriate

## Validation Steps
1. Enable nullable reference types gradually
2. Fix all nullable warnings
3. Test Polly resilience patterns
4. Verify RabbitMQ connectivity and operations
5. Run full test suite
6. Test build scripts
7. Performance validation
8. Integration testing

## Risk Areas
- **Polly Changes**: Most complex part, requires careful migration
- **Nullable Types**: Can introduce many warnings initially
- **RabbitMQ API**: Connection issues could break core functionality
- **Build Scripts**: Could break CI/CD if not updated properly

---
**Status**: 🔄 Pending
**Estimated Time**: 3-4 days
**Risk Level**: High