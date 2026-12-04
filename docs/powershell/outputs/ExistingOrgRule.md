### ExistingOrgRule
Existing RBAC rule applied to a different organization that overlaps with
the proposed rule on the current organization.

- objectId: System.String
  - The target object id of the RBAC rule.
- workloadType: System.String
  - The workload type of the RBAC rule.
- objectName: System.String
  - The target object name of the RBAC rule.
- org: SimpleOrg
  - The organization to which the RBAC rule belongs.
- cluster: Cluster
  - The cluster scope of the RBAC rule.
