# TAMAM application architecture

TAMAM separates editable Windows Forms, application services and local data. UI controls bind their runtime events after initialization; Designer files do not load user accounts or request records.

```mermaid
flowchart TD
    Forms[Windows Forms screens] --> Auth[AuthService]
    Forms --> Data[DataService]
    Forms --> Settings[SettingsService and ThemeService]
    Forms --> Reports[PdfReportService]
    Auth --> Data
    Reports --> Data
    Reports --> Writer[PdfDocumentWriter]
    Writer --> PDF[Branded PDF]
    Data --> Models[Users, requests and activity models]
    Data --> JSON[Local JSON and backups]
    Data --> CSV[Authorized CSV export]
    Settings --> Prefs[Local preferences]
```

## Access and request workflow

```mermaid
flowchart TD
    Login[Sign in] --> Ready{Password change required?}
    Ready -->|Yes| Change[Choose a new password]
    Change --> Workspace[Authorized workspace]
    Ready -->|No| Workspace
    Workspace --> Role{Account role}
    Role -->|User| Own[Own requests]
    Role -->|Technician| Assigned[Own and assigned requests]
    Role -->|Administrator| All[All requests and account management]
    Own --> New[Submit a new request]
    All --> Assign[Assign an active technician]
    New --> Assign
    Assigned --> Work[Start work]
    Assign --> Work
    Work --> Resolve[Resolve request]
    Resolve --> Close[Administrator closes request]
```

Users can edit or archive their own new requests. Administrators can restore archived requests. Service checks protect updates and exports independently of button visibility. Request comments and activities preserve context when accounts are disabled or removed.

## Storage and reports

- Accounts, requests and activities: `%LOCALAPPDATA%\MaintenanceRequestManager\data.json`.
- Appearance and language: `%LOCALAPPDATA%\MaintenanceRequestManager\settings.json`.
- Data writes use a temporary file and atomic replacement with a previous-state backup.
- PDF and CSV export re-check the current account's accessible records. They do not include password hashes or recovery keys.
- PDF output includes the TAMAM logo, issuer name and username, local issuance time with UTC offset, summary counts, request rows and page numbers.
- Local storage is not encrypted or shared across computers. Recovery uses a saved recovery key or administrator reset; no email/SMS or API service is configured.
