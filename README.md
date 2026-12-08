# CampusMart

A marketplace where students can list, find and buy items on campus.

## Status

Work in progress. **The app does not run yet, and it is not safe to deploy.**

- The server does not compile.
- The client does not build and is not connected to the server.
- Authentication and access control are unfinished.

## Tech stack

- ASP.NET Core Web API (.NET 8)
- Blazor WebAssembly client
- Entity Framework Core 9 with SQL Server LocalDB

## Project layout

| Folder | Contents |
|---|---|
| `Domain` | Entities and repository interfaces |
| `Infrastructure` | Database context, migrations and repositories |
| `Application` | Services and data transfer objects |
| `Server` | API controllers and startup |
| `Client` | Blazor pages and components |

## Requirements

- Windows with SQL Server LocalDB
- .NET SDK 8 or later, plus the .NET 8 ASP.NET Core runtime
- Visual Studio 2022, or VS Code with C# Dev Kit

## Create the database

From the repository root:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project Infrastructure
```

This creates a `CampusMart` database on `(localdb)\MSSQLLocalDB`.

## Run

These commands will work once the build errors are fixed and the server has its JWT and connection string settings. Use two terminals:

```powershell
dotnet run --project Server --launch-profile https
```

```powershell
dotnet run --project Client --launch-profile https
```
