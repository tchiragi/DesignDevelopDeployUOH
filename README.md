# Personal Supervisor Management System (PSMS)

A C#/.NET 8 console prototype for student progress reporting, supervisor review, meeting booking and senior-tutor oversight.

## Requirements
- .NET 8 SDK
- Visual Studio 2022 (or another .NET 8-compatible IDE)

## Features

The Personal Supervisor Management System includes the following functionality:

- **Student portal:** Submit academic progress check-ins, record wellbeing information and request meetings with supervisors.
- **Personal supervisor portal:** View assigned students, review their progress and arrange meetings.
- **Senior tutor overview:** Monitor student engagement, review progress updates and view meeting records.
- **Data persistence:** Store student records, progress check-ins and meeting information using JSON files.

## Project Structure

```text
DesignDevelopDeployUOH/
├── .github/
│   └── workflows/
│       └── dotnet.yml
├── src/
│   └── PSMS/
│       ├── JsonDataStore.cs
│       ├── ManagementService.cs
│       ├── Models.cs
│       ├── Program.cs
│       └── PSMS.csproj
├── tests/
│   └── PSMS.Tests/
│       ├── ManagementServiceTests.cs
│       └── PSMS.Tests.csproj
├── .gitignore
└── README.md
```

### Main Source Files

- `Program.cs` – Application entry point and console menus.
- `Models.cs` – Defines the application's data models.
- `ManagementService.cs` – Handles the core management operations.
- `JsonDataStore.cs` – Handles JSON data storage and retrieval.
- `ManagementServiceTests.cs` – Contains unit tests for the management service.

## Run
Open `src/PSMS/PSMS.csproj` in Visual Studio and run, or from this folder:

```bash
dotnet run --project src/PSMS/PSMS.csproj
```

The application creates demonstration student/supervisor records on first run. Data is stored as JSON under the application's `data` folder and persists between runs.

## Test

```bash
dotnet test tests/PSMS.Tests/PSMS.Tests.csproj
```

GitHub Actions builds and runs the tests on pushes and pull requests.

## Important prototype limitations
This is an academic prototype, not a production student-record system. It has no authentication, role-based access control, email/calendar integration, meeting conflict detection or encryption. The demo records and console role selection are for demonstrating the specified workflows only.
