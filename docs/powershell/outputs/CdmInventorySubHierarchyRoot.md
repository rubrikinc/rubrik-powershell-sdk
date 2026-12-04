### CdmInventorySubHierarchyRoot
+ The root of one workload's inventory hierarchy, listing CDM objects. V1 declares no type description, so every
+ line here is hidden.

- rootEnum: InventorySubHierarchyRootEnum
  - The workload whose inventory hierarchy this root represents.
- childConnection: CdmHierarchyObjectConnection
  - List of children.
- descendantConnection: CdmHierarchyObjectConnection
  - List of descendants.
- topLevelDescendantConnection: CdmHierarchyObjectConnection
  - List of top-level descendants (with respect to RBAC).
