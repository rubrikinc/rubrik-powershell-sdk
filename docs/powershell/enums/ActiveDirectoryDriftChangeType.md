### ActiveDirectoryDriftChangeType
Kinds of change the snapshot diff detects for one AD object.

- ACTIVE_DIRECTORY_DRIFT_CHANGE_TYPE_UNSPECIFIED - Unspecified change type.
- CREATED - Object exists in the target snapshot but not the source.
- MODIFIED - Object exists in both snapshots and at least one attribute differs.
- DELETED - Object exists in the source snapshot but not the target.
- MOVED - Object exists in both snapshots under different organizational units.
