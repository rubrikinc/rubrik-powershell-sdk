### OktaInboundProvisioningAttributes
INBOUND_PROVISIONING (To Okta) settings captured for the application.

- fullImportSchedule: System.String
  - Cron schedule for the full import of users from the app into Okta.
Absent when Okta reported no value, which is distinct from an empty one.
- incrementalImportSchedule: System.String
  - Cron schedule for the incremental import of users from the app into Okta.
Absent when Okta reported no value, which is distinct from an empty one.
- fullImportTimezone: System.String
  - IANA timezone of the full-import schedule (independent of the incremental one).
Absent when Okta reported no value, which is distinct from an empty one.
- incrementalImportTimezone: System.String
  - IANA timezone of the incremental-import schedule. Okta always reports this
as null, so it is absent even when a timezone was accepted for it.
- usernameFormat: OktaProvisioningUsernameFormat
  - How the username is formed for users imported into Okta.
- usernameExpression: System.String
  - Expression used to build the imported username (customer-defined, not a
credential).
Absent when Okta reported no value, which is distinct from an empty one.
- allowPartialMatch: System.Boolean
  - Whether an imported user may partially match an existing Okta user.
- autoActivateNewUsers: System.Boolean
  - Whether newly imported users are automatically activated.
- autoConfirmNewUsers: System.Boolean
  - Whether newly imported users are automatically confirmed (no admin review).
- autoConfirmExactMatch: System.Boolean
  - Whether exact-match imported users are automatically confirmed.
- autoConfirmPartialMatch: System.Boolean
  - Whether partial-match imported users are automatically confirmed.
- exactMatchCriteria: OktaProvisioningExactMatchCriteria
  - The attribute used to exactly match an imported user (email or username).
- importScheduleStatus: OktaProvisioningToggleStatus
  - Whether the scheduled import is enabled.
