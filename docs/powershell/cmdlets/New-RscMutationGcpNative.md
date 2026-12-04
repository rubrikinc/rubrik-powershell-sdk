# New-RscMutationGcpNative
## Subcommands
### excludedisksfrominstancesnapshot
Exclude GCP native disks from GCE instance snapshots.

- There is a single argument of type GcpNativeExcludeDisksFromInstanceSnapshotInput.
- Returns System.String.
### exportbigquerydataset
Starts a job that exports data from a BigQuery dataset snapshot. Returns the ID of the launched
taskchain.

- There is a single argument of type GcpNativeExportBigQueryDatasetInput.
- Returns AsyncJobStatus.
### exportcloudsqlinstance
Triggers an on-demand job to export a new Cloud SQL instance from the given
snapshot.

- There is a single argument of type GcpNativeExportCloudSqlInstanceInput.
- Returns AsyncJobStatus.
### exportdisk
Triggers GCP native export disk job for the given disk snapshot.

- There is a single argument of type GcpNativeExportDiskInput.
- Returns AsyncJobStatus.
### exportgceinstance
Triggers GCP native export instance job for the given GCE instance.

- There is a single argument of type GcpNativeExportGceInstanceInput.
- Returns AsyncJobStatus.
### refreshprojects
Starts jobs that re-discover the workloads in the given GCP projects. Returns the launched
taskchain ID for each project and an error ID for each project that failed.

- There is a single argument of type GcpNativeRefreshProjectsInput.
- Returns BatchAsyncJobStatus.
### restorebigquerydataset
Starts a job that restores data from a BigQuery dataset snapshot into the source dataset.
Returns the ID of the launched taskchain.

- There is a single argument of type GcpNativeRestoreBigQueryDatasetInput.
- Returns AsyncJobStatus.
### restorecloudsqlinstance
Triggers an on-demand job to restore a Cloud SQL instance from the given
snapshot.

- There is a single argument of type GcpNativeRestoreCloudSqlInstanceInput.
- Returns AsyncJobStatus.
### restoregceinstance
Triggers GCP native restore instance job for the given snapshot Rubrik ID.

- There is a single argument of type GcpNativeRestoreGceInstanceInput.
- Returns AsyncJobStatus.
