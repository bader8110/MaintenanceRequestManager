# TAMAM | تمام

**Maintenance, organized.** A bilingual Windows desktop application for managing maintenance requests, users and technician assignments.

Developed with C# and Windows Forms as a Software Engineering course project. Current version: **4.3.1**.

## Features

- Administrator, technician and user roles with service-level access checks.
- First-run administrator setup, user management, temporary password resets and recovery keys.
- Create and edit requests, assign technicians, track status and deadlines, and archive or restore requests.
- Request discussions, administrative notes and activity history.
- Search and filter by status, priority, category and dates.
- PDF reports with the TAMAM logo, the signed-in user's name, issue time, summary counts and page numbers.
- Export filtered results to CSV. Reports include only records the current account may access.
- Arabic/English interface, light/dark appearance and a globe icon for language selection.
- Twelve editable Windows Forms Designer screens and DPI-aware action buttons.
- Local JSON storage, atomic writes, backups and migration of earlier account files.

## How TAMAM works

```mermaid
flowchart TD
    Start[Open TAMAM] --> Accounts{Accounts exist?}
    Accounts -->|No| Setup[Create first administrator]
    Accounts -->|Yes| Login[Sign in]
    Setup --> Login
    Login --> Valid{Valid active account?}
    Valid -->|No| Login
    Valid -->|Yes| Password{Password change required?}
    Password -->|Yes| Change[Choose a new password]
    Password -->|No| Dashboard[Open authorized workspace]
    Change --> Dashboard
    Dashboard --> Action{Choose an action}
    Action -->|Requests| Requests[Create or update permitted requests]
    Requests --> Save[Check permissions and save local JSON]
    Save --> Dashboard
    Action -->|Reports| Export[Save authorized results as PDF or CSV]
    Export --> Dashboard
    Action -->|Preferences| Settings[Change language, theme or password]
    Settings --> Dashboard
    Dashboard --> Logout[Sign out]
    Logout --> Login
```

Administrators manage all requests and accounts. Users see their own requests; technicians also see assigned requests. See [the architecture and role workflow diagrams](ARCHITECTURE.md) for details.

## Requirements

- Windows 10/11 x64.
- .NET 8 SDK for building from source.
- Visual Studio 2022 with **.NET desktop development** for visual editing.

There are no external NuGet packages, API keys, email services or hosted servers to configure.

## Run from source

Open `MaintenanceRequestManager.sln`, select **TAMAM** as the startup project and press **F5**. Alternatively, run `RUN_PROJECT.bat` or:

```powershell
dotnet restore MaintenanceRequestManager.sln
dotnet build MaintenanceRequestManager.sln
dotnet run --project MaintenanceRequestManager\MaintenanceRequestManager.csproj
```

On a new workspace, create your administrator account in the setup screen. There are **no fixed default credentials**. Keep the recovery key private. Accounts created by an administrator must change their temporary password at first sign-in.

## Open the visual design

Build the solution once so that the custom controls are available. In **Solution Explorer > TAMAM > Forms**, right-click the main `.cs` file and select **View Designer**, or press **Shift+F7**. Open the form file, not its nested `.Designer.cs` file.

| Screen | Form file |
| --- | --- |
| Sign in | `LoginForm.cs` |
| Overview and requests | `DashboardForm.cs` |
| User management | `UsersForm.cs` |
| Add/edit user | `UserEditor.cs` |
| Create/edit request | `TicketEditor.cs` |
| Request details and discussion | `TicketDetailsForm.cs` |
| Reports | `ReportForm.cs` |
| Activity history | `ActivityForm.cs` |
| Settings | `PreferencesForm.cs` |
| Password change/recovery | `PasswordForm.cs` |
| First administrator setup | `SetupForm.cs` |
| Recovery key/temporary password | `SecretForm.cs` |

The Designer displays the actual controls. Account data, choices and counts are loaded at runtime.

## Reports

Choose **Reports > Save PDF** for active requests, or **Save PDF** in the request workspace for the filtered results. Choose a destination in the Save dialog. The report language follows the interface language. PDF pages are landscape A4, rendered at 150 DPI to preserve Arabic shaping and fonts; their text is not searchable/selectable. CSV remains available for structured data.

## Data and accounts

Application data is stored outside the repository:

- `%LOCALAPPDATA%\MaintenanceRequestManager\data.json`
- `%LOCALAPPDATA%\MaintenanceRequestManager\settings.json`

Passwords use PBKDF2-SHA256 with random salts. Recovery keys are hashed and rotated after use or password changes. Five failed attempts temporarily lock an account. Local data files are not encrypted, and this application is a single-machine workspace. Backups and account files should remain private.

## Build and checks

```powershell
dotnet run --project Tamam.Tests\Tamam.Tests.csproj
dotnet publish MaintenanceRequestManager\MaintenanceRequestManager.csproj -c Release -r win-x64 --self-contained false -o app
```

The executable check suite covers 44 cases for authentication, roles, recovery, migration, persistence, backups, workflow, report permissions and PDF structure. See [VALIDATION.md](VALIDATION.md) for tested scope and Windows-only checks. Native Windows rendering and Visual Studio Designer loading require verification on Windows.

See [ARCHITECTURE.md](ARCHITECTURE.md) for diagrams and [CHANGELOG](MaintenanceRequestManager/CHANGELOG.md) for changes.
