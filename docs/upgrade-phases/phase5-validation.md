# Phase 5: Validation

## Objective
Comprehensive testing and validation of the .NET 9 upgrade

## Validation Areas

### 1. Security Vulnerability Scanning
**Tools to Use**:
- `dotnet list package --vulnerable`
- `dotnet audit`
- Third-party security scanners

**Success Criteria**:
- Zero critical vulnerabilities
- Zero high-priority vulnerabilities
- Low/medium vulnerabilities documented and acceptable

### 2. Functional Testing
**Core Functionality**:
- Message publishing/subscribing
- Request/response patterns
- Message routing and exchanges
- Connection management
- Error handling and resilience

**Enrichers Testing**:
- Polly policies working correctly
- Serialization (JSON, Protobuf, MessagePack)
- Message context enrichment
- Global execution ID tracking
- Queue suffix handling
- Retry later functionality

### 3. Performance Validation
**Benchmarks to Run**:
- Message throughput tests
- Connection establishment performance
- Memory usage patterns
- GC pressure analysis

**Tools**:
- BenchmarkDotNet performance tests
- Memory profiling
- Load testing with RabbitMQ

### 4. Sample Applications Testing
**ASP.NET Sample**:
- Application starts successfully
- Web API endpoints functional
- Message publishing from web app
- Integration with DI container

**Console Sample**:
- Application runs without errors
- Message processing working
- Configuration loading properly

### 5. Integration Testing
**RabbitMQ Integration**:
- Connection to RabbitMQ server
- Exchange and queue creation
- Message persistence
- Dead letter handling
- Consumer acknowledgments

**DI Container Integration**:
- ServiceCollection integration
- Autofac integration
- Ninject integration (if maintained)

### 6. Build and CI/CD Validation
**Build Process**:
- Solution builds successfully
- NuGet package creation
- Build scripts execution
- PowerShell scripts working

**CI/CD Pipeline**:
- Update AppVeyor configuration
- Ensure .NET 9 SDK available
- Test execution in CI environment

## Test Plan

### Pre-Validation Checklist
- [ ] All phases 1-4 completed successfully
- [ ] No build errors or warnings
- [ ] All projects targeting .NET 9
- [ ] All packages updated to secure versions

### Security Testing
```bash
# Check for vulnerable packages
dotnet list package --vulnerable

# Run audit
dotnet audit

# Custom security scan if available
```

### Functional Testing
```bash
# Run all unit tests
dotnet test --configuration Release

# Run integration tests
dotnet test test/RawRabbit.IntegrationTests/ --configuration Release

# Run performance tests
dotnet test test/RawRabbit.PerformanceTest/ --configuration Release
```

### Sample Application Testing
```bash
# Test console sample
cd sample/RawRabbit.ConsoleApp.Sample
dotnet run

# Test ASP.NET sample
cd sample/RawRabbit.AspNet.Sample
dotnet run
# Verify web interface accessible
```

### Load Testing
- Set up RabbitMQ server
- Run high-volume message tests
- Monitor memory usage
- Verify connection pooling
- Test failover scenarios

## Success Criteria

### Security
- [ ] Zero critical or high vulnerabilities
- [ ] All packages using supported versions
- [ ] Security scan report generated

### Functionality
- [ ] All unit tests passing (100%)
- [ ] All integration tests passing (100%)
- [ ] All enrichers functioning correctly
- [ ] Sample applications working

### Performance
- [ ] Performance not degraded from previous version
- [ ] Memory usage within acceptable bounds
- [ ] Throughput meets or exceeds baseline

### Compatibility
- [ ] .NET 9 runtime compatibility confirmed
- [ ] RabbitMQ server compatibility verified
- [ ] All DI containers working

### Documentation
- [ ] Upgrade documentation complete
- [ ] API changes documented
- [ ] Breaking changes list finalized
- [ ] CLAUDE.md updated for .NET 9

## Rollback Criteria
If any of these occur, consider rollback:
- Critical functionality broken
- Significant performance degradation (>20%)
- Unresolvable security vulnerabilities introduced
- Major compatibility issues with RabbitMQ

## Final Deliverables
1. **Security Report**: Vulnerability scan results
2. **Test Report**: Complete test execution results
3. **Performance Report**: Benchmark comparison
4. **Migration Guide**: For users upgrading
5. **Breaking Changes**: Comprehensive list
6. **Updated Documentation**: All docs reflect .NET 9

---
**Status**: 🔄 Pending
**Estimated Time**: 1-2 days
**Risk Level**: Low-Medium