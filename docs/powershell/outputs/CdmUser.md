### CdmUser
A user configured on a Rubrik cluster that is being migrated to RSC.

- cdmId: System.String
  - The unique CDM identifier of the user.
- email: System.String
  - The email address of the user.
- canMigrate: System.Boolean
  - Whether the user can be migrated to RSC.
- cannotMigrateReason: CannotMigrateReasonEnum
  - The reason the user cannot be migrated, if applicable.
- username: System.String
  - The username of the user.
- cluster: Cluster
  - The Rubrik cluster to which this user belongs.
- assignedCdmRoles: list of CdmRoles
  - The roles assigned to this user.
