### DevOpsSnapshot
Represents a DevOps snapshot with essential information.

- id: System.String
  - Unique identifier of the snapshot.
- snapshotTime: DateTime
  - The time when the snapshot was created.
- expirationTime: DateTime
  - The expiration time of the snapshot.
- expiryHint: System.Boolean
  - Indicates whether the snapshot is about to expire or has expired.
- isOnDemandSnapshot: System.Boolean
  - Indicates whether the snapshot is an on-demand snapshot.
- sequenceNumber: System.Int32
  - The sequence number of the snapshot.
- workloadId: System.String
  - The ID of the workload associated with the snapshot.
