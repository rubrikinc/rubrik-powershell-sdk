### WorkloadFilter
Filters for list of workload.

- clusterUuids: list of System.Strings
  - Filter by cluster UUIDs.
- isLocal: System.Boolean
  - True if the workload is local (or undefined); false if the workload is remote.
- locationId: System.String
  - Location ID to filter objects.
- objectTypes: list of System.Strings
  - Filter by object types.
- orgIds: list of System.Strings
  - Filter by organization IDs.
- shouldIncludeRelics: System.Boolean
  - When false, exclude relic workloads from results. When true or
unset, current behavior -- relics included.
