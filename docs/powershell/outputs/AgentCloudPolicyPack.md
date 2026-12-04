### AgentCloudPolicyPack
A built-in policy pack.

- id: System.String
  - ID of the pack.
- name: System.String
  - Name of the pack.
- displayName: System.String
  - Display name of the pack.
- description: System.String
  - Description of the pack.
- category: AgentCloudPolicyPackCategory
  - Category of the pack.
- isAddedToAccount: System.Boolean
  - Whether the account has added the pack.
- activeCount: System.Int32
  - Number of the pack's policies that are active, counted only for a pack
added to the account; 0 for a pack the account has not added.
- totalCount: System.Int32
  - Number of policies in the pack.
- hasEnforcingPolicy: System.Boolean
  - Whether the pack contains a policy that blocks or asks. Adding such a pack
needs the permission to set policy enforcement.
- isEarlyAccess: System.Boolean
  - Whether the pack is in early access.
