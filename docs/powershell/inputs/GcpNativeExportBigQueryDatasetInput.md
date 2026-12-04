### GcpNativeExportBigQueryDatasetInput
Input required to export data from a BigQuery dataset snapshot.

- snapshotId: System.String
  - Snapshot Rubrik ID. Required when recoveryMode is SNAPSHOT_BASED; must
be unset otherwise.
- shouldCopyLabels: System.Boolean
  - Specifies whether to copy labels to the created tables and dataset from
the snapshot or not.
- shouldAddRubrikLabels: System.Boolean
  - Specifies whether to add Rubrik labels to the created tables and
dataset or not.
- targetGcpProjectRubrikId: System.String
  - The target GCP project's Rubrik ID.
- targetDatasetName: System.String
  - The name of the target dataset. Required. A table export may target the
source dataset's name in the same project only when the source dataset no
longer exists; use table restore to recover tables in place.
- targetLocation: GcpBigQueryLocation
  - The location of the exported dataset. If specified, creation of a new
dataset with the given name will be attempted, else it will be assumed that
the given dataset already exists.
- tablesToBeExported: list of System.Strings
  - If specified, only these tables will be recovered.
- recoveryMode: BigQueryRecoveryMode
  - Discriminator selecting the recovery data source. Required.
- sourceBigQueryDatasetRubrikId: System.String
  - Rubrik UUID of the source BigQuery dataset. Required for both recovery
modes.
- recoveryTime: DateTime
  - Point-in-time to recover to. Required when recoveryMode is PITR; must
be unset otherwise. The time must fall within the source dataset's
time-travel window.
- encryptionKey: GcpRecoveryEncryptionKeyConfig
  - Encryption configuration for the recovered resources.
