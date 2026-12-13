### EntraIdOauth2PermissionGrant
A delegated permission grant lets a client enterprise app access an API on behalf of a specific user or all users in the tenant.

- id: System.String
  - Identifier of the delegated permission grant.
- clientId: System.String
  - Service principal ID of the client app that received the delegated permissions.
- resourceId: System.String
  - Service principal ID of the API that exposes the delegated permissions.
- resourceName: System.String
  - Display name of the resource service principal. It is empty if no name is available.
- consentType: EntraIdOauth2ConsentType
  - Whether consent was granted for a specific user or for all users in the tenant.
- scopes: list of System.Strings
  - Delegated permission scopes covered by the grant.
- principalId: System.String
  - Object ID of the user covered by the grant. It is not set when the grant covers all users.
- principalName: System.String
  - Display name of the user covered by the grant, if available.
- userPrincipalName: System.String
  - User principal name of the user covered by the grant, if available.
