### ActiveDirectorySnapshotDiffObject
One AD object that changed between the compared snapshots.

- dnt: System.Int64
  - Distinguished Name Tag identifying the object within the AD database.
- name: System.String
  - Display name of the AD object.
- objectType: System.String
  - Type of the AD object (user, computer, group, organizational unit, etc.).
- changeType: ActiveDirectoryDriftChangeType
  - Type of change detected between the compared snapshots.
- ouPath: System.String
  - Organizational-unit path the object sits under.
- changedAttributeCount: System.Int64
  - Number of attributes that differ between the compared snapshots.
- lastModified: DateTime
  - Time the object was last modified, as recorded in the target snapshot.
