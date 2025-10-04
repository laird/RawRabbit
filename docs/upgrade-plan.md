# .NET 9 Upgrade and Security Remediation Plan

## Project Overview
This document outlines the comprehensive upgrade of RawRabbit from legacy .NET Framework/.NET Standard to .NET 9, addressing critical security vulnerabilities in the process.

## Current State Analysis

### Target Frameworks
- **Core Libraries**: `netstandard1.5` and `net451` (2016-2017 era)
- **ASP.NET Sample**: `netcoreapp2.0` (End-of-life since December 2018)
- **Test Projects**: `net46` (Legacy .NET Framework)

### Security-Vulnerable Dependencies
| Package | Current Version | Security Issues | Target Version |
|---------|----------------|-----------------|----------------|
| RabbitMQ.Client | 5.0.1 (2017) | Connection vulnerabilities | 7.0.0+ |
| Newtonsoft.Json | 10.0.1 (2017) | CVE-2018-0202, CVE-2019-20086 | 13.0.3+ |
| Microsoft.Extensions.* | 1.0.2/2.0.0 | Dependency resolution vulnerabilities | 9.0.0 |
| Microsoft.AspNetCore.* | 2.0.0 | End-of-life, no security patches | 9.0.0 |
| Polly | 5.3.1 (2018) | Outdated resilience patterns | 8.0.0+ |
| Autofac | 4.1.0 (2016) | Very old DI container | 8.0.0+ |
| Test SDK | 15.0.0-preview | Preview version security concerns | Latest stable |

## Upgrade Phases

### Phase 1: Target Framework Modernization
**Objective**: Update all projects to target .NET 9.0

**Tasks**:
- Update 30+ project files from legacy frameworks to `net9.0`
- Remove conditional compilation directives for old frameworks
- Clean up legacy framework references

**Success Criteria**:
- All projects build successfully with .NET 9 SDK
- No compilation errors related to framework targeting

### Phase 2: Critical Security Dependencies
**Objective**: Address high-priority security vulnerabilities

**Tasks**:
- Update RabbitMQ.Client to latest stable (7.x series)
- Update Newtonsoft.Json to patch known CVEs
- Modernize Microsoft.Extensions.* packages
- Upgrade ASP.NET Core packages

**Success Criteria**:
- Security scan shows no critical vulnerabilities
- All functionality remains intact

### Phase 3: Ecosystem Dependencies
**Objective**: Update remaining ecosystem packages

**Tasks**:
- Major Polly upgrade (5.x → 8.x with API changes)
- Autofac modernization (4.x → 8.x)
- Test framework updates
- Serialization library updates

**Success Criteria**:
- All packages use current stable versions
- Test suite passes completely

### Phase 4: Code Compatibility
**Objective**: Fix breaking changes and modernize code

**Tasks**:
- Adapt to Polly 8.x API changes
- Handle RabbitMQ.Client API changes
- Enable and fix nullable reference type warnings
- Update build automation scripts

**Success Criteria**:
- Clean build with no warnings
- All functionality verified working

### Phase 5: Validation
**Objective**: Comprehensive testing and validation

**Tasks**:
- Run security vulnerability scanning
- Execute complete test suite
- Validate sample applications
- Update CI/CD for .NET 9

**Success Criteria**:
- Zero security vulnerabilities
- All tests passing
- Samples running correctly

## Risk Mitigation

### Breaking Changes Expected
1. **Polly 8.x**: Complete API redesign - will require significant code changes
2. **RabbitMQ.Client 7.x**: Connection management changes
3. **ASP.NET Core 9.0**: DI and configuration changes
4. **Nullable Reference Types**: New compiler warnings to address

### Rollback Strategy
- Feature branch allows easy rollback
- Each phase committed separately for granular rollback
- Comprehensive testing before merge

## Success Metrics
- ✅ Zero critical security vulnerabilities
- ✅ All existing functionality preserved
- ✅ Performance improvements from .NET 9
- ✅ Modern, maintainable codebase
- ✅ Updated CI/CD pipeline

## Timeline
- **Setup**: 1 day
- **Phase 1**: 1-2 days
- **Phase 2**: 2-3 days
- **Phase 3**: 2-3 days
- **Phase 4**: 3-4 days
- **Phase 5**: 1-2 days
- **Total**: ~10-15 days

This upgrade addresses 7+ years of technical debt and eliminates critical security vulnerabilities while modernizing the entire codebase.