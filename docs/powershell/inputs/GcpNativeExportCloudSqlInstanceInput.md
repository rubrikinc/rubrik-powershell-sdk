### GcpNativeExportCloudSqlInstanceInput
Input required to export a Cloud SQL instance from a snapshot.

- snapshotId: System.String
  - Snapshot Rubrik ID.
- shouldCopyLabels: System.Boolean
  - Specifies whether to copy labels to the exported Cloud SQL instance from
the snapshot or not.
- shouldAddRubrikLabels: System.Boolean
  - Specifies whether to add Rubrik labels to the exported Cloud SQL instance
or not.
- targetGcpProjectRubrikId: System.String
  - The target GCP project's Rubrik ID.
- targetInstanceName: System.String
  - The name of the exported instance.
- targetRegion: GcpCloudAccountRegion
  - The region of the exported instance.
- targetInstanceTier: System.String
  - The machine tier of the exported instance.
Defaults to the machine tier of the source instance in the snapshot.
- targetInstanceStorageSize: System.Int32
  - The storage size of the exported instance in GiB. Must be greater than or
equal to the storage size of the source instance in the snapshot.
Defaults to the storage size of the source instance in the snapshot.
- targetEdition: GcpCloudSqlEdition
  - The edition of the exported instance.
Defaults to the edition of the source instance in the snapshot.
- targetDatabaseVersion: System.String
  - The database version of the exported instance. If specified, must be the
same major version as the source instance in the snapshot.
Defaults to the database version of the source instance in the snapshot.
- encryptionKey: GcpRecoveryEncryptionKeyConfig
  - Encryption configuration for the exported instance. A specific customer
managed key must be in the target region. Defaults to the source
instance's key, which requires the target region to match the source
region when the source instance is CMEK-encrypted.
