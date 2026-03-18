# Implementation Plan: Therapy Session Logging

**Branch**: `001-therapy-session-log` | **Date**: 2026-03-18 | **Spec**: `F:\Documents\GitHub\ClientSessionLog\specs\001-therapy-session-log\spec.md`
**Input**: Feature specification from `/specs/001-therapy-session-log/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Build a single ASP.NET Core progressive web application that lets a small number
of users sign in with Microsoft 365, cache client defaults locally for offline
use, record sessions while disconnected, synchronize queued sessions to the
existing Office 365 workbook when connectivity returns, view merged history, and
calculate current-month totals from synchronized workbook rows. The design keeps
the workbook as the source of truth and adds only the minimum client-side
offline layer required to satisfy mobile offline capture.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# 12 on .NET 8 LTS plus minimal browser JavaScript for PWA and queue behavior  
**Primary Dependencies**: ASP.NET Core Razor Pages, Microsoft.Identity.Web, `HttpClient`-based Microsoft Graph integration, service worker, IndexedDB wrapper library or thin native IndexedDB access, built-in validation and logging  
**Storage**: Existing Office 365 Excel workbook tables (`ClientMaster`, `ClientHours`) via Microsoft Graph Excel APIs, plus device-local IndexedDB for cached client defaults and pending session queue  
**Testing**: xUnit, ASP.NET Core integration tests via `WebApplicationFactory`, contract tests for workbook integration behavior, client-side sync/queue tests for offline state transitions  
**Target Platform**: Responsive PWA in modern desktop browsers, iOS Safari, and Android Chrome  
**Project Type**: Single web application with offline-capable client layer  
**Performance Goals**: Offline session save under 2 seconds locally; reconnect sync completes within 60 seconds under normal conditions; history and current-month summary load within 5 seconds for normal workbook sizes  
**Constraints**: Must preserve workbook schema compatibility; Graph row-add requires delegated `Files.ReadWrite`; Background Sync is unavailable on Safari/iOS so sync must also run on reconnect/app resume; plain UI only; minimal troubleshooting logs only; no extra server infrastructure beyond one web app and the workbook  
**Scale/Scope**: 1-5 regular users, 4 primary flows, 2 workbook tables, one offline queue, hundreds to low-thousands of session rows

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Initial Gate**

- Simplicity first: PASS WITH JUSTIFIED COMPLEXITY - offline support requires a client-side queue and service worker, but the design still stays inside one web app and avoids native/mobile split architecture.
- Data integrity: PASS - workbook remains the source of truth, queue state is explicit, and duplicate-safe synchronization is treated as a first-class design concern.
- Test-first: PASS - plan requires unit, integration, contract, and queue-state coverage before implementation.
- Pragmatic observability: PASS - logging scope remains limited to authentication failures, cache refresh failures, queue transitions, workbook read/write failures, duplicate detection, and summary calculation issues.
- Reliability scope: PASS - design avoids extra back-end services, brokers, and secondary durable stores while meeting offline requirements.

**Post-Design Re-check**

- Simplicity first: PASS - [research.md](F:\Documents\GitHub\ClientSessionLog\specs\001-therapy-session-log\research.md) keeps the solution as a single PWA and rejects native or split-frontend architecture.
- Data integrity: PASS - [data-model.md](F:\Documents\GitHub\ClientSessionLog\specs\001-therapy-session-log\data-model.md) defines queue states, synchronized record rules, and duplicate-safe synchronization requirements.
- Test-first: PASS - [quickstart.md](F:\Documents\GitHub\ClientSessionLog\specs\001-therapy-session-log\quickstart.md) includes online and offline validation flows, and the structure reserves dedicated test projects.
- Pragmatic observability: PASS - [contracts/http-routes.md](F:\Documents\GitHub\ClientSessionLog\specs\001-therapy-session-log\contracts\http-routes.md) keeps logging and sync feedback focused on actionable failures only.
- Reliability scope: PASS - the design keeps runtime behavior inside one web app, one workbook, and device-local storage, with no added server-side infrastructure.

## Project Structure

### Documentation (this feature)

```text
specs/001-therapy-session-log/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
src/
└── ClientSessionLog.Web/
  ├── Pages/
  │   ├── Sessions/
  │   ├── History/
  │   └── Summary/
  ├── wwwroot/
  │   ├── js/
  │   │   ├── offline-queue/
  │   │   └── connectivity/
  │   ├── manifest.webmanifest
  │   └── service-worker.js
  ├── Models/
  ├── Services/
  │   ├── OfflineQueue/
  │   └── Sync/
  ├── Integrations/
  │   └── GraphWorkbook/
  └── Configuration/

tests/
├── ClientSessionLog.Unit/
├── ClientSessionLog.Integration/
├── ClientSessionLog.Contract/
└── ClientSessionLog.WebClient/
```

**Structure Decision**: Use a single ASP.NET Core web project enhanced as a PWA
with a minimal client-side offline layer. This is the smallest architecture that
can satisfy cross-platform browser access and offline synchronization without
introducing native apps or extra server services.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Client-side offline queue and service worker | Offline capture and reconnect synchronization are explicit feature requirements | An online-only server-rendered app cannot save sessions while disconnected |
| Minimal client-side sync API | Queued local sessions must be pushed to the workbook after reconnect | Page-only postbacks do not provide a reliable or clean queue-flush contract across reconnect/app-resume flows |
