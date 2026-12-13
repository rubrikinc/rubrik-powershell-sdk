### SnapshotSummaryByObjectAndLocation
Snapshot summary for a single (object, location) pair.

- objectId: System.String
  - ID of the object.
- objectName: System.String
  - Name of the object.
- locationSummary: SnapshotLocation
  - Per-location snapshot summary for this object. snapshotCount is the
count for this object at this location only (not aggregated across
objects), and is always set (zero-filled when the object has no
snapshots at this location). For input location IDs that are unknown
to RSC, locationName is empty and locationType is unspecified.
