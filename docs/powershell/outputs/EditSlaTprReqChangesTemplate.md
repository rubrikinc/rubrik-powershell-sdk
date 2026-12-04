### EditSlaTprReqChangesTemplate
Template for TPR Requested Changes for Edit SLA.

- oldSlaSummary: GlobalSlaReply
  - Summary of the existing SLA Domain.
- newSlaSummary: GlobalSlaReply
  - Summary of the changes to the SLA Domain.
- shouldApplyToExistingSnapshots: System.Boolean
  - Specifies whether the changes should be applied to existing snapshots.
- shouldApplyToNonPolicySnapshots: System.Boolean
  - Specifies whether the changes should be applied to non-policy snapshots.
- templateName: System.String
  - Name of the requested changes template for quorum authorization.
