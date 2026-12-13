### GcpGcsBucketSpecificSnapshot
Snapshot information specific to the GCP GCS bucket.

- processedObjectCount: System.Int64
  - Number of objects successfully backed up.
- failedObjectCount: System.Int64
  - Number of objects that failed to back up.
- isSnapshotPartial: System.Boolean
  - Whether the snapshot is a partial backup.
- snapshotStartTime: DateTime
  - Start time of the GCS bucket backup.
- snapshotId: System.String
  - ID of the snapshot.
