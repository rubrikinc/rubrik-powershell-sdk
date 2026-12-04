### StartDisableAzureCloudAccountJobInput
Input for starting jobs to disable a cloud account feature for a list of
Azure Cloud Accounts.

- cloudAccountIds: list of System.Strings
  - Rubrik IDs of the Cloud Accounts to not be enabled.
- feature: CloudAccountFeature
  - Feature to not be enabled.
- deleteSnapshots: System.Boolean
  - Indicates whether managed snapshots should be deleted.
- sessionId: System.String
  - Session ID of the current OAuth session.
