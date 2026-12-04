### GcpNativeRestoreBigQueryDatasetInput
Input required to restore from a BigQuery dataset snapshot.

- snapshotId: System.String
  - Snapshot Rubrik ID. Required when recoveryMode is SNAPSHOT_BASED; must
be unset otherwise.
- shouldRestoreLabels: System.Boolean
  - Specifies whether to restore labels from the snapshot or not.
- shouldAddRubrikLabels: System.Boolean
  - Specifies whether to add Rubrik labels to the restored entities or not.
- tablesToBeRestored: list of System.Strings
  - Tables to be restored.
- recoveryMode: BigQueryRecoveryMode
  - Discriminator selecting the recovery data source. Required.
- sourceBigQueryDatasetRubrikId: System.String
  - Rubrik UUID of the source BigQuery dataset. Required for both recovery
modes.
- recoveryTime: DateTime
  - Point-in-time to recover to. Required when recoveryMode is PITR; must
be unset otherwise. The time must fall within the source dataset's
time-travel window.
