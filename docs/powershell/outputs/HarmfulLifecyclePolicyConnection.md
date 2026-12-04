### HarmfulLifecyclePolicyConnection
Paginated list of HarmfulLifecyclePolicy objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of HarmfulLifecyclePolicyEdges
  - List of HarmfulLifecyclePolicy objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of HarmfulLifecyclePolicys
  - List of HarmfulLifecyclePolicy objects.
- pageInfo: PageInfo
  - General information about this result page.
- lastCheckedTime: DateTime
  - Time of the last successful lifecycle policy check for this account.
