### OktaAuthServerScope
Represents an Okta Auth Server Scope backed up from a tenant snapshot.

- id: System.String
  - The scope's ID.
- name: System.String
  - The scope's name.
- displayName: System.String
  - The scope's display name (shown in user consent prompts).
- description: System.String
  - The scope's description.
- userConsent: OktaAuthServerScopeConsent
  - The scope's user-consent setting.
- isDefault: System.Boolean
  - Whether this is a default scope for new clients.
