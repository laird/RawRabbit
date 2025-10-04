# Phase 1: Target Framework Modernization

## Objective
Update all RawRabbit projects from legacy .NET Framework/.NET Standard to .NET 9.0

## Current State
- **Core Libraries**: `netstandard1.5;net451`
- **ASP.NET Sample**: `netcoreapp2.0`
- **Test Projects**: `net46`
- **Total Projects**: 30+ projects need updating

## Tasks

### 1. Update Core Library Projects
- Change `<TargetFrameworks>netstandard1.5;net451</TargetFrameworks>` to `<TargetFramework>net9.0</TargetFramework>`
- Remove conditional `ItemGroup` sections for .NET Framework
- Clean up legacy references

### 2. Update Sample Projects
- ASP.NET Sample: `netcoreapp2.0` → `net9.0`
- Console Sample: Update to `net9.0`
- Messages Sample: Update to `net9.0`

### 3. Update Test Projects
- Change from `net46` to `net9.0`
- Update test runner configurations

### 4. Clean Up Legacy Code
- Remove `#if NET451` conditional compilation
- Remove legacy framework-specific references
- Update assembly references

## Expected Challenges
- Some packages may not be compatible with .NET 9 initially
- Build errors due to missing APIs that were framework-specific
- Need to verify all conditional compilation is properly handled

## Success Criteria
- [ ] All 30+ projects build successfully with .NET 9 SDK
- [ ] No compilation errors related to target framework
- [ ] Solution builds without warnings related to framework targeting
- [ ] All projects reference only .NET 9 compatible packages

## Validation Steps
1. Run `dotnet build` on entire solution
2. Verify each project individually builds
3. Check for any remaining framework-specific conditional code
4. Ensure no legacy framework references remain

## Rollback Plan
If critical issues arise, can revert all `.csproj` files using git checkout.

---
**Status**: 🔄 Pending
**Estimated Time**: 1-2 days
**Risk Level**: Low-Medium