### EntraIdAdminConsentRequestPolicy
An admin consent request policy controls how users request administrator approval for app permissions in the tenant.

- id: System.String
  - Identifier of the admin consent request policy.
- isEnabled: System.Boolean
  - Controls whether users can request administrator approval for app permissions.
- notifyReviewers: System.Boolean
  - Controls whether reviewers are notified about admin consent requests.
- remindersEnabled: System.Boolean
  - Controls whether reviewers receive reminders before admin consent requests expire.
- requestDurationInDays: System.Int32
  - Specifies how many days an admin consent request remains open before it expires.
