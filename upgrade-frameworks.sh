#!/bin/bash

# Phase 1: Target Framework Modernization Script
# This script updates all project files from legacy frameworks to .NET 9

echo "=== Phase 1: Target Framework Modernization ==="
echo "Updating 32 project files to target .NET 9..."

# Function to update a single project file
update_project() {
    local file="$1"
    echo "Updating: $file"

    # Backup original file
    cp "$file" "$file.bak"

    # Update target frameworks to net9.0
    sed -i 's|<TargetFrameworks>.*</TargetFrameworks>|<TargetFramework>net9.0</TargetFramework>|g' "$file"
    sed -i 's|<TargetFramework>net46</TargetFramework>|<TargetFramework>net9.0</TargetFramework>|g' "$file"
    sed -i 's|<TargetFramework>netcoreapp[0-9.]*</TargetFramework>|<TargetFramework>net9.0</TargetFramework>|g' "$file"

    # Remove conditional compilation property groups for old frameworks
    sed -i '/PropertyGroup.*TargetFramework.*netstandard/,/PropertyGroup>/d' "$file"
    sed -i '/PropertyGroup.*TargetFramework.*net451/,/PropertyGroup>/d' "$file"
    sed -i '/PropertyGroup.*TargetFramework.*net46/,/PropertyGroup>/d' "$file"

    # Remove conditional ItemGroups for .NET Framework
    sed -i '/ItemGroup.*TargetFramework.*net451/,/ItemGroup>/d' "$file"
    sed -i '/ItemGroup.*TargetFramework.*net46/,/ItemGroup>/d' "$file"
    sed -i '/ItemGroup.*TargetFramework.*netstandard/,/ItemGroup>/d' "$file"

    # Clean up empty lines
    sed -i '/^[[:space:]]*$/N;/^\n$/d' "$file"
}

# Update all project files
find . -name "*.csproj" -not -path "./docs/*" | while read -r file; do
    update_project "$file"
done

echo "=== Framework updates completed! ==="
echo "Testing build..."