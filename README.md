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
- Serilog & Audit logging

## Project Structure

```text
ItshooReach/
├── src/                              # All production source code
│   ├── ItshooReach.Web/              # Presentation layer (MVC UI, controllers, middleware)
│   ├── ItshooReach.Application/      # Application layer (services, DTOs, interfaces)
│   └── ItshooReach.Infrastructure/   # Infrastructure (EF Core, DbContext, repositories)
│
├── tests/                            # All test projects grouped together
│   ├── ItshooReach.ControllerTests/  # Unit tests for controllers
│   ├── ItshooReach.ServiceTests/     # Unit tests for application services
│   └── ItshooReach.IntegrationTests/ # Integration / end-to-end tests
│
├── docs/                             # Documentation
│   └── assets/                       # Images, banners, diagrams
│
├── .gitignore
├── README.md
└── ItshooReach.sln                   # Solution file
```

The solution follows a layered architecture where the web project depends on the application layer, and the infrastructure layer provides persistence details.

## Getting Started

1. Install the .NET 10 SDK.
2. Clone the repository.
3. Restore dependencies:
   - `dotnet restore`
4. Configure database settings before first run (see Database Setup).

## Database Setup

1. Locate the `ItshooReachDB` connection string key.
2. Replace the connection string value with your local SQL Server/LocalDB instance details.
3. Save the file and continue with migrations or app startup.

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

## Contact

<p align="center"><a href="https://www.linkedin.com/in/hesham-salah-sa"><img src="https://raw.githubusercontent.com/maurodesouza/profile-readme-generator/master/src/assets/icons/social/linkedin/default.svg" width="40" alt="linkedin logo" /></a>&nbsp;&nbsp;&nbsp;&nbsp;<a href="mailto:hesham.salah.sa@gmail.com"><img src="https://cdn.jsdelivr.net/gh/simple-icons/simple-icons/icons/gmail.svg" alt="Email" width="40" /></a>&nbsp;&nbsp;&nbsp;&nbsp;<a href="https://github.com/hesham-salah-sa"><img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/github/github-original.svg" alt="GitHub" width="40" /></a></p>
