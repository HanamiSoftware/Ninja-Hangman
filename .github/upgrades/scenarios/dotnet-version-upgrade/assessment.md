# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [D:\Lavori\Francesco Personale\Progetti 2026\Ninja Hangman\Ninja Hangman\Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj)
  - [Ninja Hangman.Droid.csproj](#ninja-hangmandroidcsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 2 | 1 require upgrade |
| Total NuGet Packages | 20 | 1 need upgrade |
| Total Code Files | 7 |  |
| Total Code Files with Incidents | 1 |  |
| Total Lines of Code | 116 |  |
| Total Number of Issues | 2 |  |
| Estimated LOC to modify | 0+ | at least 0,0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [D:\Lavori\Francesco Personale\Progetti 2026\Ninja Hangman\Ninja Hangman\Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | net10.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Ninja Hangman.Droid.csproj](#ninja-hangmandroidcsproj) | netcoreapp3.1-android | 🟢 Low | 1 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 19 | 95,0% |
| ⚠️ Incompatible | 0 | 0,0% |
| 🔄 Upgrade Recommended | 1 | 5,0% |
| ***Total NuGet Packages*** | ***20*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Microsoft.Extensions.Configuration | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Logging | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | 10.0.0 | 10.0.14 | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | È consigliabile eseguire l'aggiornamento del pacchetto NuGet |
| Microsoft.Extensions.Options | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Extensions.Primitives | 10.0.0 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Controls | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Controls.Build.Tasks | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Controls.Core | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Controls.Xaml | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Core | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Essentials | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Graphics | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |
| Microsoft.Maui.Resizetizer | 10.0.110 |  | [Ninja Hangman.csproj](#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Ninja Hangman.Droid.csproj</b><br/><small>netcoreapp3.1-android</small>"]
    P2["<b>📦&nbsp;Ninja Hangman.csproj</b><br/><small>net10.0</small>"]
    P1 --> P2
    click P1 "#ninja-hangmandroidcsproj"
    click P2 "#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj"

```

## Project Details

<a id="d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj"></a>
### D:\Lavori\Francesco Personale\Progetti 2026\Ninja Hangman\Ninja Hangman\Ninja Hangman.csproj

#### Project Info

- **Current Target Framework:** net10.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 4
- **Lines of Code**: 74
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;Ninja Hangman.Droid.csproj</b><br/><small>netcoreapp3.1-android</small>"]
        click P1 "#ninja-hangmandroidcsproj"
    end
    subgraph current["Ninja Hangman.csproj"]
        MAIN["<b>📦&nbsp;Ninja Hangman.csproj</b><br/><small>net10.0</small>"]
        click MAIN "#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj"
    end
    P1 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

#### Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Configuration | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Hosting.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Logging | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | Explicit | 10.0.0 | 10.0.14 | È consigliabile eseguire l'aggiornamento del pacchetto NuGet |
| Microsoft.Extensions.Options | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Extensions.Primitives | 🔗*Transitive* | 10.0.0 |  | ✅Compatible |
| Microsoft.Maui.Controls | Explicit | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Controls.Build.Tasks | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Controls.Core | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Controls.Xaml | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Core | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Essentials | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Graphics | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |
| Microsoft.Maui.Resizetizer | 🔗*Transitive* | 10.0.110 |  | ✅Compatible |

<a id="ninja-hangmandroidcsproj"></a>
### Ninja Hangman.Droid.csproj

#### Project Info

- **Current Target Framework:** netcoreapp3.1-android
- **Proposed Target Framework:** net10.0-android
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 3
- **Number of Files with Incidents**: 1
- **Lines of Code**: 42
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Ninja Hangman.Droid.csproj"]
        MAIN["<b>📦&nbsp;Ninja Hangman.Droid.csproj</b><br/><small>netcoreapp3.1-android</small>"]
        click MAIN "#ninja-hangmandroidcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;Ninja Hangman.csproj</b><br/><small>net10.0</small>"]
        click P2 "#d:lavorifrancesco-personaleprogetti-2026ninja-hangmanninja-hangmanninja-hangmancsproj"
    end
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

