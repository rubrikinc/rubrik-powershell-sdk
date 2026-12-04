### PolarisInventorySubHierarchyRoot
+ The root of one workload's inventory hierarchy, listing Polaris objects. V1 declares no type description, so
+ every line here is hidden.

- rootEnum: InventorySubHierarchyRootEnum
  - The workload whose inventory hierarchy this root represents.
- childConnection: PolarisHierarchyObjectConnection
  - List of children.
- descendantConnection: PolarisHierarchyObjectConnection
  - List of descendants.
- topLevelDescendantConnection: PolarisHierarchyObjectConnection
  - List of top-level descendants (with respect to RBAC).
