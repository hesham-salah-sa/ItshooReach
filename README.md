# ItshooReach

![ItshooReach Banner](docs/assets/banner.svg)

## Overview

ItshooReach is an ASP.NET Core MVC contacts management application built with clean project separation for web, application, and infrastructure concerns.

## Features

- Contact management workflows (create, read, update, delete)
- Country-related data support for contact records
- Authentication and authorization with ASP.NET Core Identity

## Tech Stack

- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity

## Project Structure

```text
.
|-- ItshooReach.Web/                 # Presentation layer (MVC UI, controllers, startup, middleware)
|-- ItshooReach.Application/         # Application layer (services, contracts, DTOs, business logic)
|-- ItshooReach.Infrastructure/      # Data access layer (DbContext, repositories, EF Core migrations)
|-- ItshooReach.ControllerTests/     # Unit tests for MVC controllers
|-- ItshooReach.ServiceTests/        # Unit tests for application services
|-- ItshooReach.IntegrationTests/    # Integration tests for end-to-end web behavior
|-- docs/assets/                     # README and documentation assets (banner/images)
`-- ItshooReach.sln                  # Solution entry point
```

The solution follows a layered architecture where the web project depends on the application layer, and the infrastructure layer provides persistence details.

## Getting Started

1. Install the .NET 10 SDK.
2. Clone the repository.
3. Restore dependencies:
   - `dotnet restore`
4. Configure database settings before first run (see Database Setup).

## Database Setup

1. Open `ItshooReach.Web/appsettings.json`.
2. Locate the `ItshooReachDB` connection string key.
3. Replace the connection string value with your local SQL Server/LocalDB instance details.
4. Save the file and continue with migrations or app startup.

> Do not commit real environment-specific credentials to source control.

## Running the Application

Start the web app from the solution root:

- `dotnet run --project ItshooReach.Web`

Then open the URL printed in the terminal (commonly `http://localhost:5153`).

## Migrations

Apply EF Core migrations using:

- `dotnet ef database update --project ItshooReach.Infrastructure --startup-project ItshooReach.Web`

The application is also configured to apply pending migrations during startup.

## UI Overview

The MVC UI includes practical enhancements such as styled action buttons, icons, and readable layouts to keep contact management simple and clear.
