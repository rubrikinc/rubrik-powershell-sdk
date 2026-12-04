### AirBlockMessageConfig
Admin-configured content of the in-session message served when a policy
blocks or asks.

MUST stay in sync with the dataplane's
api/proto/predibase_api/rac_policies/v1/rac_policies.proto.

- disclosure: AirBlockMessageDisclosure
  - How much policy detail the message discloses.
- customMessage: System.String
  - Plain text appended to the served message. Empty means none; at most 250
characters.
