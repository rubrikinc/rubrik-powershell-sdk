### ActiveDirectorySnapshotComparisonJobSummary
Per-change-type breakdown for one snapshot comparison session.

- totalChanges: System.Int64
  - Total changed objects, equal to the sum of the per-change-type counts.
- addedCount: System.Int64
  - Objects created in the target snapshot that did not exist in the source.
- modifiedCount: System.Int64
  - Objects present in both snapshots whose attributes changed.
- deletedCount: System.Int64
  - Objects deleted in the target snapshot relative to the source.
- movedCount: System.Int64
  - Objects that moved to a different organizational unit between snapshots.
