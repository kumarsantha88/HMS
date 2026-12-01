# Hospital Management System (HMS) – WPF / .NET 8

A modular starter solution for a desktop HMS using WPF, Prism MVVM, EF Core and SQL Server.

## Included
- **Patient Management:** create and search patients (MRN, name, DOB, gender, contact fields).
- **Laboratory Management:** create lab orders and list current orders; application service supports saving a result.
- **HL7 Integration:** basic HL7 v2 message parsing for MSH, PID, OBR and OBX segments.
- **Medical Device Integration:** adapter abstraction plus a development simulator. No real analyzer protocol is implemented.
- **Tests:** MSTest coverage for HL7 parser success and missing-OBX validation.
- **Database:** SQL Server create and development seed scripts.

## Prerequisites
- Windows 10/11
- Visual Studio 2022 (17.8 or later) with **.NET desktop development** workload
- .NET 8 SDK
- SQL Server Express / Developer / LocalDB and SSMS (optional)

## Setup
1. Extract the ZIP and open `HospitalManagementSystem.sln` in Visual Studio 2022.
2. Edit `src/Hms.Desktop/appsettings.json` and set `ConnectionStrings:Hms` for your SQL Server instance. LocalDB is configured by default.
3. In SSMS, execute `database/01_CreateDatabase.sql`, then `database/02_SeedDevelopmentData.sql`.
4. Restore NuGet packages and build the solution (x64 or Any CPU).
5. Set `Hms.Desktop` as startup project and run (F5).
6. Select **Patient Management** to add/search patients; create a lab order from **Laboratory Management** using an existing patient database ID.
7. Open **HL7 / Device Integration**, connect the simulator and parse the sample ORU message. Paste messages using carriage-return-separated segments.
8. Run tests with Test > Run All Tests, or `dotnet test tests/Hms.Tests/Hms.Tests.csproj`.

## Projects
- `Hms.Domain` – entities and core domain state.
- `Hms.Application` – service and integration contracts.
- `Hms.Infrastructure` – EF Core SQL Server persistence and integration adapters.
- `Hms.Desktop` – Prism WPF shell, navigation, views and view models.
- `Hms.Tests` – MSTest tests.

## Architecture
WPF views bind to Prism `BindableBase` view models. View models call application interfaces. Infrastructure implements those interfaces and persists data through EF Core. Device and HL7 integration contracts are kept outside the UI so vendor-specific implementations can be substituted.

## Important implementation notes
- This is a **starter implementation**, not a complete production hospital information system. Authentication, authorization, role management, appointments, admissions, billing, pharmacy, inventory, audit trails, consent, backups, encryption/key management, monitoring, and disaster recovery are not included.
- The supplied HL7 parser is intentionally minimal. It does not implement full HL7 escaping, repetitions, components, ACK workflows, conformance profiles, message persistence, retry queues, or secure transport. Validate all inbound messages against the sending device/vendor specification.
- The simulator does not communicate with a physical analyzer. Implement the adapter for the actual instrument protocol (e.g. ASTM, HL7 over MLLP/TCP, serial, or vendor SDK), including framing, checksums, ACK/NAK, timeout, reconnect, duplicate handling, and traceable message storage.
- Do not use sample patient data for real clinical decisions. Before deployment, perform privacy/security review, threat modelling, clinical workflow validation, integration testing, backup/restore testing, and applicable regulatory review.
- For production, add immutable audit records for patient/result changes, least-privilege database identities, encrypted transport and storage, secrets management, validation of units/reference ranges, and approval/release workflows for results.

## Known starter limitations
- Patient add form exposes only MRN and names; DOB defaults to today and gender to Unknown. Extend the form and validation before real use.
- Search refresh currently runs as the search text changes; add debounce/cancellation for large datasets.
- Result persistence is available through `ILabService.SaveResultAsync`, but a result review/release UI and HL7-to-order reconciliation workflow are not yet implemented.
- The desktop app uses a simple SQL Server connection string in appsettings for local development. Use a secure configuration provider for deployed environments.
