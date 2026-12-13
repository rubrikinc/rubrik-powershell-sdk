### OktaItpAlertMetadata
Okta Identity Threat Protection (ITP) alert resource metadata, in the shape
of the CrowdStrike and Defender alert metadata.

- targetIdentityName: System.String
  - Target identity name.
- targetIdentitySource: System.String
  - Target identity source name.
- targetIdentityType: ViolationPrincipalType
  - Target identity type.
- targetIdentityUniqueIdentifier: System.String
  - Target identity unique identifier.
- targetPrivilegeType: PrivilegeType
  - Target identity privilege type.
- targetIdpType: IdpType
  - Target identity IDP type.
- targetIdentityStatus: IdentityStatus
  - Target identity status.
- actorIdentityName: System.String
  - Actor identity name.
- actorIdentityId: System.String
  - Identity ID of the actor.
- actorIdentityType: ViolationPrincipalType
  - Type of the actor identity.
- actorPrivilegeType: PrivilegeType
  - Privilege type of the actor identity.
