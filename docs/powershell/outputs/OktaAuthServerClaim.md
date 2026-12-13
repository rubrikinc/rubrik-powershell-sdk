### OktaAuthServerClaim
Represents an Okta Auth Server Claim backed up from a tenant snapshot.

- id: System.String
  - The claim's ID.
- name: System.String
  - The claim's name.
- type: OktaAuthServerClaimType
  - The claim's type (ID token vs access token).
- valueType: OktaAuthServerClaimValueType
  - The claim's value type.
- value: System.String
  - The claim's value (expression or group filter, depending on value_type).
- scopeCount: System.Int32
  - Number of scopes referenced by this claim's conditions.
- status: OktaAuthServerClaimStatus
  - The claim's status.
