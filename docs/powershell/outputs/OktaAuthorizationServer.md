### OktaAuthorizationServer
Represents an Okta Authorization Server backed up from a tenant snapshot.

- id: System.String
  - The authorization server's ID.
- name: System.String
  - The authorization server's name.
- status: OktaAuthServerStatus
  - The authorization server's status.
- audience: System.String
  - The authorization server's audience (single value; Okta enforces 1).
- issuerUrl: System.String
  - The token issuer URL (read-only, derived by Okta).
- scopesCount: System.Int32
  - Number of scopes defined on this authorization server.
- claimsCount: System.Int32
  - Number of claims defined on this authorization server.
- accessPoliciesCount: System.Int32
  - Number of access policies defined on this authorization server.
- trustedServersCount: System.Int32
  - Number of authorization servers trusted by this server (i.e. the size of
its trusted_server_ids list).
