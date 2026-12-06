# C# Framework Extensions

[![License](https://img.shields.io/github/license/Hawkynt/C--FrameworkExtensions)](LICENSE)
[![Language](https://img.shields.io/github/languages/top/Hawkynt/C--FrameworkExtensions?color=8957D5)](https://github.com/Hawkynt/C--FrameworkExtensions)
[![CI](https://github.com/Hawkynt/C--FrameworkExtensions/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Hawkynt/C--FrameworkExtensions/actions/workflows/ci.yml)
![Last Commit](https://img.shields.io/github/last-commit/Hawkynt/C--FrameworkExtensions?branch=main)
![Activity](https://img.shields.io/github/commit-activity/m/Hawkynt/C--FrameworkExtensions)

[![Stars](https://img.shields.io/github/stars/Hawkynt/C--FrameworkExtensions?color=FFD700)](https://github.com/Hawkynt/C--FrameworkExtensions/stargazers)
[![Forks](https://img.shields.io/github/forks/Hawkynt/C--FrameworkExtensions?color=008080)](https://github.com/Hawkynt/C--FrameworkExtensions/network/members)
[![Issues](https://img.shields.io/github/issues/Hawkynt/C--FrameworkExtensions)](https://github.com/Hawkynt/C--FrameworkExtensions/issues)
![Code Size](https://img.shields.io/github/languages/code-size/Hawkynt/C--FrameworkExtensions?color=4CAF50)
![Repo Size](https://img.shields.io/github/repo-size/Hawkynt/C--FrameworkExtensions?color=FF9800)

[![NuGet](https://img.shields.io/badge/packages-NuGet.org-004880?logo=nuget)](https://www.nuget.org/profiles/Hawkynt)

> The .NET base class libraries leave gaps — methods that obviously belong on a type and are not there, and whole types you end up rewriting in every project. These packages fill both, and **Backports** lets the same code use modern C# on runtimes that never had it.

![C--FrameworkExtensions](docs/hero.svg)

## 🧭 Vision

The .NET base class libraries are missing things in two different ways: methods that obviously belong
on a type and are not there, and whole types you end up writing again in every project. These packages
fill both, and the Backports package adds a third — letting code written against modern C# compile and
run on runtimes that predate it.

The aim is that reaching for an extension should feel like reaching for the BCL: the method is where
you would have looked for it, named what you would have called it, and available on the oldest target
you still have to support.

## ✨ Features

- Extension methods on the BCL types, placed where you would look for them
- The types the BCL lacks, rather than a copy of them per project
- **Backports** — modern C# language and library features on runtimes that never had them
- Split per assembly surface (Corlib, WinForms, WPF, `System.Drawing`, ASP.NET, Win32, DirectoryServices, Office) so a project takes only what it uses
- Multi-targeted from .NET Framework through current .NET

## 📦 Installation

```bash
dotnet add package FrameworkExtensions.Corlib
```

Every package is listed in the [package table](#-packages) below; take only the ones matching the
assemblies your project already references.

## 🚀 Quick start

```csharp
using System;

// Methods that should have been on the type in the first place.
"a,b,,c".Split(',').Where(i => !string.IsNullOrEmpty(i)).ForEach(Console.WriteLine);
```

The complete surface of each package is generated into its own `REFERENCE.md`, linked from the
package's README on nuget.org.

## 📚 Packages

| Package | Description | Version | Downloads |
| --- | --- | --- | --- |
| [FrameworkExtensions.Backports](https://www.nuget.org/packages/FrameworkExtensions.Backports) | Extensions to assure newer compiler features work in older versions. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.Backports)](https://www.nuget.org/packages/FrameworkExtensions.Backports/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.Backports)](https://www.nuget.org/stats/packages/FrameworkExtensions.Backports?groupby=Version) |
| [FrameworkExtensions.Corlib](https://www.nuget.org/packages/FrameworkExtensions.Corlib) | Extensions for every type of project. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.Corlib)](https://www.nuget.org/packages/FrameworkExtensions.Corlib/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.Corlib)](https://www.nuget.org/stats/packages/FrameworkExtensions.Corlib?groupby=Version) |
| [FrameworkExtensions.ASP.NET](https://www.nuget.org/packages/FrameworkExtensions.ASP.NET) | Extensions to ASP.NET. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.ASP.NET)](https://www.nuget.org/packages/FrameworkExtensions.ASP.NET/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.ASP.NET)](https://www.nuget.org/stats/packages/FrameworkExtensions.ASP.NET?groupby=Version) |
| [FrameworkExtensions.DirectoryServices](https://www.nuget.org/packages/FrameworkExtensions.DirectoryServices) | Extensions to DirectoryServices. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.DirectoryServices)](https://www.nuget.org/packages/FrameworkExtensions.DirectoryServices/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.DirectoryServices)](https://www.nuget.org/stats/packages/FrameworkExtensions.DirectoryServices?groupby=Version) |
| [FrameworkExtensions.Microsoft.Office](https://www.nuget.org/packages/FrameworkExtensions.Microsoft.Office) | Extensions to Microsoft Office. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.Microsoft.Office)](https://www.nuget.org/packages/FrameworkExtensions.Microsoft.Office/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.Microsoft.Office)](https://www.nuget.org/stats/packages/FrameworkExtensions.Microsoft.Office?groupby=Version) |
| [FrameworkExtensions.Microsoft.Win32](https://www.nuget.org/packages/FrameworkExtensions.Microsoft.Win32) | Extensions to Microsoft.Win32. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.Microsoft.Win32)](https://www.nuget.org/packages/FrameworkExtensions.Microsoft.Win32/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.Microsoft.Win32)](https://www.nuget.org/stats/packages/FrameworkExtensions.Microsoft.Win32?groupby=Version) |
| [FrameworkExtensions.PresentationCore](https://www.nuget.org/packages/FrameworkExtensions.PresentationCore) | Extensions to WPF. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.PresentationCore)](https://www.nuget.org/packages/FrameworkExtensions.PresentationCore/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.PresentationCore)](https://www.nuget.org/stats/packages/FrameworkExtensions.PresentationCore?groupby=Version) |
| [FrameworkExtensions.System.Drawing](https://www.nuget.org/packages/FrameworkExtensions.System.Drawing) | Extensions to System.Drawing. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.System.Drawing)](https://www.nuget.org/packages/FrameworkExtensions.System.Drawing/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.System.Drawing)](https://www.nuget.org/stats/packages/FrameworkExtensions.System.Drawing?groupby=Version) |
| [FrameworkExtensions.System.Windows.Forms](https://www.nuget.org/packages/FrameworkExtensions.System.Windows.Forms) | Extensions to WindowsForms. | [![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.System.Windows.Forms)](https://www.nuget.org/packages/FrameworkExtensions.System.Windows.Forms/) | [![NuGet Downloads](https://img.shields.io/nuget/dt/FrameworkExtensions.System.Windows.Forms)](https://www.nuget.org/stats/packages/FrameworkExtensions.System.Windows.Forms?groupby=Version) |

## 🛠️ Building

```bash
# Restore + build a single package (cross-platform packages build anywhere):
dotnet build Corlib.Extensions/Corlib.Extensions.csproj --configuration Release

# Run the unit tests (Windows; multi-target frameworks):
dotnet test Tests/Corlib.Tests/Corlib.Tests.csproj --configuration Release
```

CI builds the cross-platform packages on Linux and runs the test suite on
Windows across the supported target frameworks — see
[`CI/CD`](.github/workflows/README.md).

## 🤝 Contributing

- give credit to ***Hawkynt*** when using
- please open **pull requests** if you add something
- report issues and get in contact via [GitHub](https://github.com/Hawkynt/C--FrameworkExtensions/issues)

See [CONTRIBUTING](CONTRIBUTING.md) for the contribution rules.

## ❤️ Support

If this project saves you time or money, consider supporting its development:

[![GitHub Sponsors](https://img.shields.io/badge/GitHub-Sponsor-EA4AAA?logo=githubsponsors)](https://github.com/sponsors/Hawkynt)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-00457C?logo=paypal)](https://www.paypal.me/hawkynt)

## 📜 License

Licensed under LGPL-3.0-or-later — see [LICENSE](LICENSE).
