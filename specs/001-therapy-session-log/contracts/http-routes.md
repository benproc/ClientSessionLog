# HTTP Route Contract: Therapy Session Logging

## Overview

The application exposes a small authenticated web surface for a plain responsive PWA. Routes support browser access on desktop, iOS, and Android. Offline capture uses a small JSON sync API in addition to user-facing page routes.

## Authentication

- All protected application routes require an authenticated Microsoft 365 user with delegated access to the target workbook.
- The authenticated user must have permission to the workbook file in Office 365.
- Offline queue operations on the client may continue while offline, but synchronization endpoints require a valid authenticated session.

## Page Routes

### GET /

Purpose:
- Redirect authenticated users to the session entry screen.
- Redirect unauthenticated users to sign-in.

Responses:
- `302` to `/sessions/new` for authenticated users
- `302` to sign-in flow for unauthenticated users

### GET /sessions/new

Purpose:
- Display the session entry screen.

View data:
- Active client list from cached server-side or Graph-loaded `ClientMaster`
- For selected client: default fee and default location
- Default date set to today
- Default hours set to `1`
- Default visit type set to `p`
- Current connectivity/sync status indicator

Behavior:
- Renders a plain form optimized for narrow mobile widths and desktop browsers.
- Bootstraps client-side offline storage and queue capabilities.

### GET /sessions/history

Purpose:
- Display synchronized history plus locally queued pending items.

View data:
- Synchronized workbook rows sorted by `sessionDate` descending, then `rowIndex` descending
- Pending or failed offline queue items with visible sync status

Responses:
- `200` with merged history list
- `200` with empty-state message if neither synchronized rows nor pending local items exist

### GET /summary/current-month

Purpose:
- Display the current calendar month summary.

View data:
- Current month label
- Total fees charged from synchronized workbook rows only
- Total synchronized session count
- Session count per location
- Optional count of pending offline current-month items shown separately from synchronized totals

Responses:
- `200` with summary data
- `200` with zero-state summary when no current-month synchronized sessions exist

## Sync API Routes

### GET /api/bootstrap

Purpose:
- Provide the minimum online bootstrap data the client needs to support offline capture.

Response body:
- Current authenticated user context
- Active clients with defaults
- Queue policy metadata
- Table/schema version metadata for cache invalidation

Responses:
- `200` with bootstrap payload
- `401` if not authenticated

### POST /api/sessions/sync

Purpose:
- Accept one or more queued offline session items and synchronize them to the workbook.

Request body:
- Array of queued session payloads including:
	- `localId`
	- `clientCode`
	- `sessionDate`
	- `hours`
	- `visitType`
	- `fee`
	- `location`

Success response:
- `200` with per-item synchronization result including:
	- `localId`
	- `status` (`synced` or `rejected`)
	- workbook row reference when available

Failure response:
- `400` for invalid payloads
- `401` for expired authentication
- `409` when duplicate-safe correlation detects an already synchronized item
- `502` or `503` for recoverable workbook persistence failures

Validation rules:
- `clientCode` must exist in active `ClientMaster`
- `sessionDate` must be a valid date
- `hours` must be greater than `0`
- `fee` must be numeric and non-negative
- `location` must not be blank
- `localId` must be present and stable across retries

### POST /api/clients/refresh

Purpose:
- Refresh client defaults cache used for offline entry.

Responses:
- `200` with latest active client list and cache version
- `401` if not authenticated
- `502` or `503` when workbook reads fail

## PWA Assets

### GET /manifest.webmanifest

Purpose:
- Expose install metadata for the PWA.

### GET /service-worker.js

Purpose:
- Register the service worker that caches the application shell and assists with reconnect behavior.

## Workbook Integration Expectations

- Reads from `ClientMaster` populate both the live UI and the device cache.
- Synchronization writes append rows to `ClientHours`.
- History and summary routes read workbook-backed synchronized rows on demand.
- Client-side queue state remains local and is not treated as synchronized until Graph confirms workbook persistence.
- When Graph returns transient workbook errors, the application logs the failure context and returns a recoverable per-item sync result.
- Because Background Sync is not universally supported, the client must attempt queue flush on reconnect and application resume, not only via service-worker background events.
