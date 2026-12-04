### RefOneof
Snapshot reference for one side of the comparison.

- snapshotId: System.String
  - FID of an existing snapshot available on the CDM cluster.
- downloadConfig: DownloadActiveDirectorySnapshotFromLocationInput
  - Download an archived or replicated snapshot before comparison.
- odsConfig: BaseOnDemandSnapshotConfigInput
  - Create an on-demand snapshot before comparison. Valid on target only.
