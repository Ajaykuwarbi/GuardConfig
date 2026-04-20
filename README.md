# 🛡️ GuardConfig

[![NuGet](https://img.shields.io/nuget/v/GuardConfig.svg)](https://www.nuget.org/packages/GuardConfig)
[![NuGet Downloads](https://img.shields.io/nuget/dt/GuardConfig.svg)](https://www.nuget.org/packages/GuardConfig)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)

**Fail-fast configuration validation for ASP.NET Core.** 

GuardConfig ensures that your application crashes *immediately* at startup if critical configuration settings (like database connection strings, API keys, or essential URLs) are missing or invalid, preventing unpredictable runtime failures.

## 📦 Installation

```bash
dotnet add package GuardConfig
```

## 🚀 Quick Start

1. Define your configuration class using standard DataAnnotations.
2. Register it with `AddGuardedOptions<T>` in your `Program.cs`.

```csharp
public class AppSettings
{
    [Required]
    [Url]
    public string ExternalApiUrl { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 10)]
    public string ApiKey { get; set; } = string.Empty;
}
```

In `Program.cs`:
```csharp
var builder = WebApplication.CreateBuilder(args);

// This validates the options on startup. If validation fails, 
// the app will immediately crash with a clear error report.
builder.Services.AddGuardedOptions<AppSettings>("AppSettings");
```

## 📜 License
MIT License
