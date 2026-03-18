# Feature Specification: Therapy Session Logging

**Feature Branch**: `001-therapy-session-log`  
**Created**: 2026-03-18  
**Status**: Draft  
**Input**: User description: "I am building a simple application to record when a client visits for a therapy session. The interface should be simple and plain. Users need to be able to access via iOS, Android mobile devices as well as through a browser. There needs to be a screen where client details can be input, and defaults should be used wherever possible. Dates should default to today. Fee information and location should default to defaults set for each client in a ClientMaster store. There should be a second screen where a user can see a history of client sessions that have been logged. There should be a third screen which gives a summary for the current calendar month, showing total fees charged, total number of sessions per location."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Log a Client Session (Priority: P1)

As a therapist or authorized staff member, I want to quickly record a client session using prefilled defaults so that each visit is captured accurately with minimal manual entry.

**Why this priority**: Recording a session is the core business action. Without it, the application provides no operational value.

**Independent Test**: Can be fully tested by selecting a client with existing defaults, confirming the date defaults to today, saving a session, and verifying the saved record contains the expected client, date, fee, and location values.

**Acceptance Scenarios**:

1. **Given** a client exists in ClientMaster with default fee and default location, **When** the user opens the session entry screen and selects that client, **Then** the form shows today's date by default and prepopulates fee and location from that client's defaults.
2. **Given** the user has prepopulated session details on the entry screen, **When** the user saves the session, **Then** the system stores the session and confirms that the session was logged successfully.
3. **Given** the user changes a prefilled fee or location before saving, **When** the session is saved, **Then** the saved session uses the user-entered values for that session without changing the stored defaults for the client.
4. **Given** the device has no network connectivity, **When** the user saves a valid session, **Then** the system stores the session locally on the device and clearly indicates that the session is pending synchronization.

---

### User Story 2 - Review Session History (Priority: P2)

As a therapist or authorized staff member, I want to view previously logged client sessions so that I can confirm records, review recent activity, and find past visits.

**Why this priority**: Once sessions are logged, users need a reliable history view to verify and reference prior entries. This supports day-to-day trust in the system.

**Independent Test**: Can be fully tested by logging multiple sessions, opening the history screen, and verifying the list displays saved sessions with the expected client, date, fee, and location information.

**Acceptance Scenarios**:

1. **Given** one or more sessions have been logged, **When** the user opens the history screen, **Then** the system shows a list of logged sessions with enough detail to identify each visit.
2. **Given** multiple sessions exist for the same and different clients, **When** the user views the history screen, **Then** the sessions are shown in reverse chronological order by default.
3. **Given** no sessions have been logged yet, **When** the user opens the history screen, **Then** the system shows an empty-state message instead of a blank or broken screen.
4. **Given** some sessions were captured while offline and have not yet synchronized, **When** the user opens the history screen, **Then** the system shows those sessions with a visible pending-sync status distinct from synchronized sessions.

---

### User Story 3 - Synchronize Offline Sessions (Priority: P3)

As a therapist or authorized staff member, I want sessions captured while offline to synchronize automatically when connectivity returns so that the workbook remains complete without re-entering data.

**Why this priority**: Offline capture is essential to reliable field use on mobile devices, but it depends on the ability to log sessions locally first.

**Independent Test**: Can be fully tested by saving one or more sessions offline, restoring connectivity, and verifying those sessions are synchronized once to the workbook and no longer marked as pending.

**Acceptance Scenarios**:

1. **Given** one or more valid sessions were saved while the device was offline, **When** connectivity is restored, **Then** the system attempts synchronization automatically without requiring the user to re-enter the sessions.
2. **Given** an offline session has already been synchronized successfully, **When** the device reconnects again or synchronization is retried, **Then** the system does not create a duplicate workbook row for the same session.
3. **Given** synchronization fails after connectivity returns, **When** the failure occurs, **Then** the system keeps the session in a pending or failed state and provides enough feedback for the user to understand that the record has not yet reached the back end.

---

### User Story 4 - View Current Month Summary (Priority: P4)

As a therapist or authorized staff member, I want to see a summary for the current calendar month so that I can understand total fees charged and session counts by location without manual calculation.

**Why this priority**: Monthly reporting is valuable, but it depends on session records already existing and synchronized. It is less critical than capture, history review, and reliable offline sync.

**Independent Test**: Can be fully tested by logging sessions across one or more locations in the current month, opening the summary screen, and verifying the totals and location counts match the underlying records.

**Acceptance Scenarios**:

1. **Given** sessions have been logged in the current calendar month, **When** the user opens the monthly summary screen, **Then** the system shows the total fees charged for the current month.
2. **Given** current-month sessions exist across multiple locations, **When** the user opens the monthly summary screen, **Then** the system shows the total number of sessions for each location.
3. **Given** no sessions have been logged in the current calendar month, **When** the user opens the monthly summary screen, **Then** the summary shows zero totals and no invalid calculations.

### Edge Cases

- What happens when a client selected on the session entry screen has no default fee or no default location in ClientMaster?
- What happens when a user attempts to save a session with required details missing or invalid?
- How does the system handle a session date entered outside the current month while the monthly summary only reports current-month totals?
- How does the system behave when two users log sessions for the same client close together?
- What happens when a client has a history of sessions across multiple locations with different fees?
- What happens when the device goes offline after the user opens the entry screen but before the session is saved?
- How does the system avoid creating duplicate back-end records if the same offline session is retried after an uncertain network failure?
- What happens when client defaults are unavailable because the device has not yet refreshed local client data before going offline?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST provide a simple, plain interface that can be used from mobile devices and web browsers.
- **FR-002**: The system MUST provide a session entry screen where a user can record a therapy session for a client.
- **FR-003**: The system MUST allow the user to select or identify a client from the ClientMaster data set when entering a session.
- **FR-004**: The system MUST default the session date to the current date when a new session entry is started.
- **FR-005**: The system MUST default the fee and location fields from the selected client's values stored in ClientMaster.
- **FR-006**: The system MUST allow the user to override the default date, fee, and location for an individual session before saving.
- **FR-007**: The system MUST save each session as a distinct record that remains available in session history and monthly summary views.
- **FR-008**: The system MUST prevent incomplete or invalid session records from being saved and MUST explain what needs to be corrected.
- **FR-009**: The system MUST provide a history screen that lists previously logged sessions with enough detail for a user to identify each entry.
- **FR-010**: The history screen MUST show the most recent sessions first by default.
- **FR-011**: The system MUST provide a current calendar month summary screen.
- **FR-012**: The monthly summary screen MUST show the total fees charged for sessions logged in the current calendar month.
- **FR-013**: The monthly summary screen MUST show the total number of sessions per location for sessions logged in the current calendar month.
- **FR-014**: The system MUST recalculate history and monthly summary information from saved session records so that totals remain consistent with the underlying data.
- **FR-015**: The system MUST provide clear feedback when a session is saved successfully or when a save fails.
- **FR-016**: The system MUST record sufficient operational logs to support troubleshooting of failed saves, failed loads, and summary calculation issues during development and early use.
- **FR-017**: The system MUST allow a user on a mobile device to create and save a session while offline.
- **FR-018**: The system MUST store offline-created sessions locally on the device until synchronization succeeds.
- **FR-019**: The system MUST clearly distinguish synchronized sessions from pending or failed offline sessions in the user experience.
- **FR-020**: The system MUST attempt to synchronize pending offline sessions automatically when connectivity is reestablished.
- **FR-021**: The system MUST prevent the same offline-captured session from being written more than once to the back end during synchronization retries.
- **FR-022**: The system MUST ensure that the monthly summary is based on synchronized back-end records and MUST not overstate totals because of duplicate or unsynchronized entries.
- **FR-023**: The system MUST make the client data needed for offline session entry available on the device before offline capture is attempted.

### Key Entities *(include if feature involves data)*

- **ClientMaster**: The source record for a client, including identifying details and default values used when creating a new session such as default fee and default location.
- **Session Record**: A single logged therapy visit for a client, including the client reference, session date, charged fee, location, and creation details needed to distinguish one session from another.
- **Offline Session Queue Item**: A locally stored session awaiting synchronization, including the session payload, local creation timestamp, synchronization status, and a unique client-side identifier used to avoid duplicate writes.
- **Monthly Location Summary**: A derived summary for the current calendar month containing total fees charged overall and session counts grouped by location.

## Assumptions

- The application is intended for a very small number of users and does not require complex workflow approval, high-volume processing, or advanced operational infrastructure.
- ClientMaster records already exist or will be managed outside the scope of this feature.
- Users who can access the application are already authorized to view and record client session information.
- Default fee and location values come from the selected client's ClientMaster record, but users may change them for an individual session entry.
- The current month summary uses the calendar month based on the organization's normal operating date context.
- The application may cache the client data needed for session entry on the device so that offline entry remains possible after a prior successful online refresh.
- Offline use is primarily required on mobile devices; browser behavior may depend on platform capabilities but must still preserve captured data when offline support is available.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In routine use with clients that have defaults configured, users can log a new session in under 30 seconds from opening the entry screen to successful save.
- **SC-002**: 95% of successful session entries require no more than three manual field changes before saving.
- **SC-003**: 100% of sessions shown in history and included in the current month summary match the saved session records for client, date, fee, and location when validated against a representative test dataset.
- **SC-004**: Users can complete the three primary tasks of the product, logging a session, reviewing history, and viewing the current month summary, from iOS, Android, and browser access paths without needing a separate workflow for each platform.
- **SC-005**: For a representative month of normal usage, the monthly summary is available to the user in under 5 seconds and requires no manual recalculation outside the application.
- **SC-006**: 95% of valid sessions captured offline synchronize to the back end automatically within 60 seconds of connectivity being restored under normal operating conditions.
- **SC-007**: In validation testing, synchronization retries do not create duplicate back-end session records for the same offline-captured session.
