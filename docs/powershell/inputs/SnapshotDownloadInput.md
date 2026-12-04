### SnapshotDownloadInput
SnapshotDownloadInput identifies a snapshot to download from an archival
location before it is used for recovery.

- snapshotId: System.String
  - ID of the snapshot to download (UUID).
- archivalLocationId: System.String
  - ID of the archival location to download the snapshot from (UUID).
- slaId: System.String
  - ID of the SLA Domain to apply to the downloaded snapshot (UUID).
