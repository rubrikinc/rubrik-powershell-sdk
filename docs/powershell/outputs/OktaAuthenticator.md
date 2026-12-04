### OktaAuthenticator
Authenticator information.

- id: System.String
  - The authenticator's ID.
- name: System.String
  - The authenticator's display name.
- type: OktaAuthenticatorType
  - The authenticator's type.
- status: OktaAuthenticatorStatus
  - The authenticator's status.
- methods: list of OktaAuthenticatorMethodTypes
  - The methods enabled for this authenticator.
- policiesCount: System.Int32
  - The number of policies that reference this authenticator.
- applicationsCount: System.Int32
  - The number of applications that reference this authenticator.
- identityProvidersCount: System.Int32
  - The number of identity providers that reference this authenticator.
- key: System.String
  - The authenticator's key, e.g. "okta_verify" or "webauthn".
