### AirPolicyRules
Policy rules message that represents the JSON structure for policy rules.

- effect: PolicyEffect
  - Effect determines the outcome when all checks pass (Allow or Deny).
- rules: list of AirPolicyRules
  - Rules for this policy to apply.
- exceptions: list of AirPolicyRules
  - Exceptions to the policy rules. If a context matches any exception rule,
no violation will be created regardless of whether the main rules match.
Exceptions are evaluated with OR logic - matching any single exception
prevents a violation from being created.
- scope: list of AirPolicyRules
  - Scope restricts which contexts this policy applies to.
Empty = global; when set, all scope rules must match for the policy
to fire. Only agent_rule, tool_rule and connection_rule are allowed.
- enforcedSurfaces: list of AirPolicySurfaces
  - Surfaces on which this policy is enforced in realtime -- the surfaces
whose blocking pipelines load this policy. Only interactions on a
listed surface can produce a blocking violation; interactions on any
other surface are skipped even when the rules would otherwise match.

Does NOT gate monitoring: see monitored_surfaces below.
- monitoredSurfaces: list of AirPolicySurfaces
  - Surfaces on which this policy produces monitoring findings -- the
violations raised by offline session evaluation and shown as alerts.
A session finding whose location maps to an unlisted surface is
dropped even when the rules matched.

Independent of enforced_surfaces, and meaningful for every
enforcement type (a MONITOR policy has no enforced surfaces at all).
"Block on tool calls, alert everywhere" and "block on tool calls,
alert only on prompts" are both expressible.

Backwards-compat: an empty list means "monitor on every surface",
preserving the behavior of policies authored before this field
existed. Field numbers MUST stay in sync with the dataplane's
api/proto/predibase_api/rac_policies/v1/rac_policies.proto.
- blockMessage: AirBlockMessageConfig
  - What the end user and agent see when this policy blocks or asks. Unset
means the policy inherits the account-level default message. Omitting
this field on edit leaves the stored value unchanged; to revert an
override, send it with an unspecified disclosure and no custom message.
Stored regardless of enforcement type and read only when a block or ask
is served.
