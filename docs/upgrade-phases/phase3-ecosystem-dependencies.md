# Phase 3: Ecosystem Dependencies

## Objective
Update remaining ecosystem packages to modern, secure versions

## Packages to Update

### Polly 5.3.1 → 8.0.0+
- **Impact**: High - Resilience patterns throughout codebase
- **Breaking Changes**: Complete API redesign in v8
- **Migration**: Requires significant code changes

### Autofac 4.1.0 → 8.0.0+
- **Impact**: Medium - DI container integration
- **Breaking Changes**: Registration API changes
- **Migration**: Update container registration patterns

### Test Frameworks
- **Microsoft.NET.Test.Sdk**: `15.0.0-preview` → `17.8.0+`
- **xunit**: `2.3.0` → `2.6.0+`
- **Moq**: `4.7.137` → `4.20.0+`
- **Impact**: Low-Medium - Test execution framework

### Serialization Libraries
- **MessagePack**: `1.7.3.4` → `2.5.0+`
- **protobuf-net**: `2.3.2` → `3.2.0+`
- **ZeroFormatter**: `1.6.4` → Latest available
- **Impact**: Medium - Serialization enrichers

### Other Dependencies
- **BenchmarkDotNet**: `0.10.3` → `0.13.0+`
- **Serilog**: Various versions → Latest stable
- **Stateless**: `3.0.0` → `5.13.0+`

## Tasks

### 1. Polly Major Upgrade (Critical)
```xml
<PackageReference Include="Polly" Version="8.2.0" />
```
**Breaking Changes**:
- `Policy.Handle<>()` → `ResilienceStrategy` pattern
- `ExecuteAsync()` → New execution model
- Circuit breaker API completely changed

**Migration Required**:
- Update all policy definitions
- Change execution patterns
- Update error handling

### 2. Autofac Upgrade
```xml
<PackageReference Include="Autofac" Version="8.0.0" />
```
**Changes**:
- Registration syntax updates
- Lifetime scope changes
- Module pattern updates

### 3. Test Framework Updates
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
<PackageReference Include="xunit" Version="2.6.4" />
<PackageReference Include="Moq" Version="4.20.70" />
```

### 4. Serialization Updates
```xml
<PackageReference Include="MessagePack" Version="2.5.140" />
<PackageReference Include="protobuf-net" Version="3.2.26" />
```

## Major Breaking Changes Expected

### Polly 8.x API Changes
**Old Pattern**:
```csharp
var policy = Policy
    .Handle<Exception>()
    .WaitAndRetryAsync(3, retryAttempt =>
        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

await policy.ExecuteAsync(async () => await SomeOperation());
```

**New Pattern**:
```csharp
var strategy = new ResilienceStrategyBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromSeconds(1),
        BackoffType = DelayBackoffType.Exponential
    })
    .Build();

await strategy.ExecuteAsync(async token => await SomeOperation(), CancellationToken.None);
```

## Success Criteria
- [ ] All ecosystem packages updated to current versions
- [ ] Polly 8.x integration working correctly
- [ ] All tests passing with updated frameworks
- [ ] Serialization enrichers functioning
- [ ] Performance benchmarks running
- [ ] No compatibility issues

## Validation Steps
1. Update packages incrementally
2. Fix Polly API usage throughout codebase
3. Verify Autofac DI registration
4. Run complete test suite
5. Test serialization with all formats
6. Run performance benchmarks
7. Validate all enrichers working

## Risk Areas
- **Polly Migration**: Most complex change, affects resilience patterns
- **Serialization**: Breaking changes could affect message compatibility
- **Test Runners**: Could break CI/CD pipeline

---
**Status**: 🔄 Pending
**Estimated Time**: 2-3 days
**Risk Level**: High (due to Polly changes)