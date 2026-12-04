### CdmSSOGroup
An SSO group configured on a Rubrik cluster that is being migrated to RSC.

- cdmId: System.String
  - The unique CDM identifier of the SSO group.
- name: System.String
  - The name of the SSO group.
- canMigrate: System.Boolean
  - Whether the SSO group can be migrated to RSC.
- cannotMigrateReason: CannotMigrateReasonEnum
  - The reason the SSO group cannot be migrated, if applicable.
- cluster: Cluster
  - The Rubrik cluster to which this SSO Group belongs.
- assignedCdmRoles: list of CdmRoles
  - The roles assigned to this SSO Group.
