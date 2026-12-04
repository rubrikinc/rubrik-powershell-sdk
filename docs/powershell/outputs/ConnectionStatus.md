### ConnectionStatus
Connection status details of a SaaS organization.

- status: SaasConnectionStatus
  - The status of the connection.
- lastUpdated: DateTime
  - The date and time the connection status was last updated.
- expirationTime: DateTime
  - The date and time the connection expires.
- authenticationMethod: SaasAuthenticationMethod
  - How RSC authenticates to the SaaS organization.
- isAppUpgradeRequired: System.Boolean
  - Whether the organization must install the current Rubrik app and
re-authorize to stay connected.
- orgId: System.String
  - ID of the Saas App organization.
