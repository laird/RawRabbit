# Phase 2: Critical Security Dependencies

## Objective
Address high-priority security vulnerabilities by updating critical dependencies

## Security Vulnerabilities Addressed

### RabbitMQ.Client 5.0.1 → 7.0.0+
- **Issues**: Connection handling vulnerabilities, memory leaks
- **Impact**: High - Core messaging functionality
- **Breaking Changes**: Connection API changes expected

### Newtonsoft.Json 10.0.1 → 13.0.3+
- **CVE-2018-0202**: Denial of Service via malformed JSON
- **CVE-2019-20086**: Denial of Service via deeply nested objects
- **Impact**: High - JSON serialization used throughout

### Microsoft.Extensions.* 1.0.2/2.0.0 → 9.0.0
- **Issues**: Dependency resolution vulnerabilities, EOL packages
- **Impact**: Medium-High - DI container and configuration
- **Breaking Changes**: API changes in DI registration

### Microsoft.AspNetCore.* 2.0.0 → 9.0.0
- **Issues**: End-of-life since December 2018, no security patches
- **Impact**: High - Web API functionality in samples
- **Breaking Changes**: Major API changes expected

## Tasks

### 1. Update RabbitMQ.Client
```xml
<PackageReference Include="RabbitMQ.Client" Version="7.0.0" />
```
- Update connection handling code
- Test all messaging operations

### 2. Update Newtonsoft.Json
```xml
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```
- Verify serialization compatibility
- Test custom converters

### 3. Update Microsoft.Extensions Packages
```xml
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.0" />
<PackageReference Include="Microsoft.Extensions.Configuration.*" Version="9.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging.*" Version="9.0.0" />
```

### 4. Update ASP.NET Core Packages
```xml
<PackageReference Include="Microsoft.AspNetCore.*" Version="9.0.0" />
```

## Expected Breaking Changes

### RabbitMQ.Client 7.x
- Connection factory API changes
- Channel management updates
- Event handling modifications

### ASP.NET Core 9.0
- Startup class changes
- DI container registration changes
- Middleware configuration updates

## Success Criteria
- [ ] All critical security packages updated
- [ ] Security scan shows no critical vulnerabilities
- [ ] All existing functionality preserved
- [ ] Integration tests pass
- [ ] Sample applications start successfully

## Validation Steps
1. Run security vulnerability scan
2. Execute full integration test suite
3. Start and test sample applications
4. Verify RabbitMQ connectivity
5. Test JSON serialization/deserialization

## Risk Mitigation
- Update packages incrementally
- Test after each major package update
- Keep detailed logs of changes made
- Prepare rollback for each package separately

---
**Status**: 🔄 Pending
**Estimated Time**: 2-3 days
**Risk Level**: High