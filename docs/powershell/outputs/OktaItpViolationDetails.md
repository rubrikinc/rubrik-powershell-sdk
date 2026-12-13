### OktaItpViolationDetails
Okta Identity Threat Protection (ITP) alert violation details. One
violation is stored per Okta System Log event.

- eventType: System.String
  - Okta System Log eventType, e.g. security.session.detect_client_roaming.
- eventUuid: System.String
  - Okta System Log event uuid. Also stored as the violation origin id.
- detectionTime: DateTime
  - Time Okta published the event.
- oktaUserId: System.String
  - Okta id of the affected user (also defines the violation resource).
- userAlternateId: System.String
  - Login (usually email) of the affected user.
- userDisplayName: System.String
  - Display name of the affected user.
- actorId: System.String
  - Okta id of the entity that reported the event.
- detectionDescription: System.String
  - Okta's outcome reason, e.g. the ASN and IP change of a roaming session,
else its detection name.
- clientIp: System.String
  - Client IP address.
- clientCountry: System.String
  - Client country.
- riskLevel: System.String
  - Risk level reported by Okta (LOW, MEDIUM or HIGH).
- detectionName: System.String
  - Okta detection name, e.g. Session Influenced User Risk.
- riskReasons: System.String
  - Reasons that contributed to the risk level.
- policyDisplayName: System.String
  - Display name of the policy or app whose post-auth reevaluation failed.
Set for policy.auth_reevaluate.fail.
- userIdpType: IdpType
  - Identity provider of the affected user when the alert was ingested. Set by
policy-management-service, not by the caller.
- userDomainFid: System.String
  - Rubrik's identifier for the domain or tenant the affected user belonged to
when the alert was ingested. Set by policy-management-service, not by the
caller.
- systemLogUrl: System.String
  - Link to the event in the Okta Admin Console System Log. Empty when the
tenant's org URL is unknown or on a custom domain.
- mitreTactic: System.String
  - MITRE ATT&CK tactic of the detection, derived from event_type and
detection_name. Empty when the detection maps to none. Set by
policy-management-service, not by the caller.
