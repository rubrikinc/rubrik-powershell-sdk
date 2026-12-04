### InventorySubHierarchyRoot
+ The root of one workload's inventory hierarchy. Its connections list from the root's node, named by
+ root_enum. V1 declares no type description, so every line here is hidden.

- rootEnum: InventorySubHierarchyRootEnum
  - The workload whose inventory hierarchy this root represents.
- childConnection: HierarchyObjectConnection
  - List of children.
- descendantConnection: HierarchyObjectConnection
  - List of descendants.
- topLevelDescendantConnection: HierarchyObjectConnection
  - List of top-level descendants (with respect to RBAC).
