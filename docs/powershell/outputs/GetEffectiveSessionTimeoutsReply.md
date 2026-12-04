### GetEffectiveSessionTimeoutsReply
Response containing effective session timeouts and per-org breakdown
for the authenticated user.

- effectiveSessionTimeoutInSeconds: System.Int32
  - Effective session timeout across all orgs, in seconds.
- effectiveInactivityTimeoutInSeconds: System.Int32
  - Effective inactivity timeout across all orgs, in seconds.
- isInactivityTimeoutEnabled: System.Boolean
  - Whether the inactivity timeout is enabled (true if enabled in any org).
- perOrgConfigs: list of PerOrgSessionTimeoutConfigs
  - Session timeout configuration for each org the user belongs to.
