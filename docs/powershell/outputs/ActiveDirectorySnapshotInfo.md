### ActiveDirectorySnapshotInfo
Snapshot details modeled after CdmSnapshot.

- id: System.String
  - Snapshot FID.
- date: DateTime
  - Time the snapshot was taken.
- isLocallyUnavailable: System.Boolean
  - True when the snapshot can no longer be read from the CDM cluster: the
snapshot service does not have it, or it has no local or rehydrated
location without an expiration date. This includes a downloaded snapshot
whose rehydrated copy has expired again. False when the snapshot is
available or when availability could not be determined.
