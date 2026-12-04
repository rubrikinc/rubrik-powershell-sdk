### VsphereNamespaceChildTypeConnection
Paginated list of VsphereNamespaceChildType objects with additional pagination information. Use `nodes` if per-object cursors are not needed. Each page of the results will include at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of VsphereNamespaceChildTypeEdges
  - List of VsphereNamespaceChildType objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of VsphereNamespaceChildTypes
  - List of VsphereNamespaceChildType objects.
- pageInfo: PageInfo
  - General information about this page of results.
- count: System.Int32
  - Total number of VsphereNamespaceChildType objects matching the request arguments.
