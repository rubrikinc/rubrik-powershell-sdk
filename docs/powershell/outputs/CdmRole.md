### CdmRole
A role configured on a Rubrik cluster that is being migrated to RSC.

- cdmId: System.String
  - The unique CDM identifier of the role.
- cdmName: System.String
  - The name of the role on the Rubrik cluster.
- rscName: System.String
  - The name to assign to the role when migrated to RSC.
- description: System.String
  - The description of the role.
- canMigrate: System.Boolean
  - Whether the role can be migrated to RSC.
- cannotMigrateReason: CannotMigrateReasonEnum
  - The reason the role cannot be migrated, if applicable.
- cluster: Cluster
  - The Rubrik cluster to which this role belongs.
- isPartiallyUnavailable: System.Boolean
  - True if the role contains at least one rule that cannot be migrated, false otherwise.
