### OktaTenantStatsNode
Statistics for Okta tenant data.

- isAnySnapshotTaken: System.Boolean
  - Whether any snapshot has been taken for the tenants.
- latestUserCount: System.Int64
  - Latest total count of users across all tenants.
- latestGroupCount: System.Int64
  - Latest total count of groups across all tenants.
- protectedObjects: list of System.Strings
  - List of protected object types (e.g., Users, Groups).
- noOfTenants: System.Int32
  - Total number of Okta tenants.
