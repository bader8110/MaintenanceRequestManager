# TAMAM 4.3 validation — 6 December 2026

- Windows-targeted build completed with warnings treated as errors: 0 warnings, 0 errors.
- 44 executable checks passed, including the existing 36 account, permissions, recovery, migration, persistence, backup, workflow, CSV and rollback checks.
- New report checks: forced password change blocks reports; archive exclusion in summary; selected ID deduplication; unauthorized report ID rejected; empty user scope; signed-out export rejected; multi-page PDF container; empty page container rejection.
- A PDF written by the actual C# PDF container was parsed in strict mode by pypdf and rendered independently by PyMuPDF. Verified 3 pages, landscape A4 dimensions, JPEG page images, and Unicode author metadata.
- LoginForm and DashboardForm now have declarative InitializeComponent methods and nested Designer files. Their controls are actual application controls, not separate mockups. Dashboard data/authentication initialization is deferred until runtime load. The two main forms have public parameterless constructors and form metadata.
- All 12 application forms now have independent, declarative Designer files and public parameterless constructors. Secondary dialogs inherit directly from Form. All authentication/data access for secondary dialogs is deferred until runtime OnLoad. Visual Studio Designer loading remains pending manual Windows verification.
- Windows GUI rendering, the System.Drawing PDF page renderer, DPI behavior and native SaveFileDialog were not executed on the Linux build host. Check_Layout.bat includes isolated Windows-only login layout and PDF renderer checks. Including that checker does not mean it has passed.
- Portable package bundles the official Windows x64 .NET 8 runtime and the compiled application. ZIP integrity, MZ executable headers, runtime files, embedded branding and absence of account data are checked during packaging.
- PDF pages are rasterized at 150 DPI to preserve Arabic shaping and branding. Text is not selectable/searchable. PDF export is local and requires no external service or API key.

## 4.3 regression checks

- All 12 form declarations match their Designer partial classes and project metadata. Each designer control reference resolves to a declared field. No auth/data service calls, lambdas or loops occur in Designer initialization.
- Secondary form constructors initialize controls only. Runtime binding preserves existing service authorization; no account or request data ships in either ZIP.
- TamamButton now measures with the live drawing context after handle creation, uses the same NoPadding/SingleLine flags when painting, and recalculates on font/DPI changes. Preferred width includes icon and margins; dialog command bars wrap.
- Windows-only checker covers actual form trees and English/Arabic captions after font changes, at simulated 100/125/150/200% scales. It is supplied for Windows verification and has not been executed on Linux.

## 4.3.1

Language actions use a vector globe in the login switch and the owner-drawn settings language choices. Windows-targeted release build and the existing 44 executable checks passed. Native rendering of the globe still requires Windows verification.
