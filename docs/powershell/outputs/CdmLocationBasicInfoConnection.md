### CdmLocationBasicInfoConnection
Paginated list of CdmLocationBasicInfo objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of CdmLocationBasicInfoEdges
  - List of CdmLocationBasicInfo objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of CdmLocationBasicInfos
  - List of CdmLocationBasicInfo objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of CdmLocationBasicInfo objects matching the request arguments.
