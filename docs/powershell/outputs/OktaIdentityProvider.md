### OktaIdentityProvider
Represents an Okta Identity Provider backed up from a tenant snapshot.
Field set is dictated by the Okta MVP granular-recovery API contract;
fields are flat (no oneof) because the UI table renders all rows the
same way regardless of IdP type.

- id: System.String
  - Unique object ID of the identity provider (UUID).
- name: System.String
  - Display name (e.g. "Azure AD - prod").
- type: OktaIdpType
  - IdP category -- derived from the source IdP type string by the
convertor.
- status: OktaIdpStatus
  - Lifecycle status from the source.
- ssoUrl: System.String
  - Single Sign-On URL -- populated for SAML2 IdPs (extracted from the
Protocol JSON path `endpoints.sso.url`); empty string for OIDC,
Social, and IDV IdPs which do not expose an SSO endpoint.
- provisioningAction: OktaIdpProvisioningAction
  - JIT provisioning action -- extracted from the Policy JSON path
`provisioning.action`.
- matchAttribute: System.String
  - Subject match descriptor: `subject.matchAttribute` when set (only for
matchType=CUSTOM_ATTRIBUTE), else a humanized `subject.matchType`
(e.g. "Username", "Email"). Empty when the IdP carries no subject
mapping.
- assignedGroupsCount: System.Int32
  - Number of groups assigned to this IdP via JIT provisioning settings --
computed from the IdP DAO's assignment-groups array.
- routingRulesCount: System.Int32
  - Number of IdP Discovery Policy routing rules that reference this IdP --
computed by counting OktaPolicyRule rows whose IdpsInclude array
contains this IdP's ID.
- profileMappingStatus: OktaProfileMappingStatus
  - Whether profile mappings were configured for this IdP at backup time.
- identityProviderSchema: OktaApplicationSchema
  - The identity provider's user profile schema in the snapshot. Null when the
snapshot holds no schema for the identity provider. Only the identity
providers list fills it.
