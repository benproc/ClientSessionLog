# Quickstart: Therapy Session Logging

## Goal

Run the application locally as a secure offline-capable PWA against an existing Office 365 Excel workbook that contains `ClientMaster` and `ClientHours` tables.

## Prerequisites

- .NET 8 SDK installed
- Access to the target Microsoft 365 tenant
- An existing `.xlsx` workbook stored in OneDrive for Business or SharePoint Online
- The workbook contains worksheet tables compatible with:
  - `ClientMaster`
  - `ClientHours`
- A Microsoft Entra app registration for the web application
- A test user account with access to the workbook file
- HTTPS enabled in local development, because service workers require a secure context

## Workbook Preparation

1. Confirm the workbook is an `.xlsx` file stored in Office 365 business storage.
2. Confirm the client defaults table contains columns equivalent to:
   - `Client`
   - `Current`
   - `DefaultFee`
   - `DefaultLocation`
3. Confirm the session table contains columns equivalent to:
   - `Client`
   - `Date`
   - `Hours`
   - `Private?`
   - `Fee`
   - `Locations`
   - `SyncId`
4. Add a new column named `SyncId` to the `ClientHours` Excel table.
5. Format `SyncId` as a text/general column in Excel. Existing rows may be left blank.
6. Do not manually populate `SyncId` for normal usage; the application will write it for new synchronized rows.
7. Record the workbook drive item identifier or resolvable workbook path for Graph access.

## Microsoft Entra App Registration

1. Register a web application in Microsoft Entra ID.
2. Configure it as a confidential client web app.
3. Add local development redirect URIs for the HTTPS callback path.
4. Grant delegated Microsoft Graph permissions:
   - `Files.ReadWrite`
   - `User.Read`
   - `openid`
   - `profile`
5. Ensure the test user can consent, or pre-consent as required by tenant policy.
6. Create a development client secret and store it outside source control.

## Local Configuration

Provide configuration values for:

- Tenant ID
- Client ID
- Client secret
- Workbook drive item ID or workbook path
- Worksheet/table names for `ClientMaster` and `ClientHours`
- `SyncId` column name in `ClientHours`
- Logging level

## Run the Application

1. Restore dependencies.
2. Start the web application locally over HTTPS.
3. Sign in with a Microsoft 365 account that has workbook access.
4. Open the application from:
   - a desktop browser
   - an iOS browser
   - an Android browser
5. Confirm the app installs or loads as a PWA-capable site with service worker registration.

## Manual Validation Flow

### Online validation

1. Open the session entry screen.
2. Select an active client and confirm:
   - date defaults to today
   - fee defaults from `ClientMaster`
   - location defaults from `ClientMaster`
3. Save a new session online and confirm it synchronizes immediately.
4. Open history and confirm the saved row appears as synchronized.
5. Open current month summary and confirm totals reflect the synchronized session.

### Offline validation

1. Refresh client data while online.
2. Disable network connectivity on the device or browser.
3. Open or reload the app shell and confirm the session entry screen still loads.
4. Save a valid session while offline and confirm it is stored locally with a pending-sync indicator.
5. Open history and confirm the pending local item is visible and distinct from synchronized rows.
6. Re-enable connectivity.
7. Confirm the app automatically attempts synchronization when the app regains connectivity or resumes.
8. Confirm the local item transitions to synchronized and appears in workbook-backed history.
9. Confirm the synchronized workbook row contains a populated `SyncId` value.
10. Confirm reconnect retries do not create duplicate workbook rows with the same `SyncId`.

## Operational Notes

- Use a service worker to cache the application shell and static assets.
- Use IndexedDB for cached client defaults and the offline session queue.
- Attempt queue flush on reconnect and on app resume; use Background Sync only as an optional enhancement where supported.
- If Graph workbook row-add returns a transient `504`, retry with correlation logging and duplicate-safe safeguards.
- Keep logging focused on authentication failures, cache refresh failures, queue transitions, workbook sync failures, fallback fee resolution, and summary mismatches.
- Do not add extra infrastructure such as message brokers, separate mobile apps, or second durable back-end stores in the initial release.
