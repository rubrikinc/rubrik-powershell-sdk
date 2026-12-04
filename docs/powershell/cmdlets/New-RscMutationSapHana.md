# New-RscMutationSapHana
## Subcommands
### addsystem
Adds a SAP HANA system to a Rubrik cluster so its databases can be protected.

- There is a single argument of type AddSapHanaSystemInput.
- Returns AddSapHanaSystemReply.
### bulkrecoverdatabases
Not supported yet: the Rubrik cluster rejects this call as not implemented. To recover a SAP HANA database to a point in time, use recoverSapHanaDatabaseToPointInTime.

- There is a single argument of type BulkRecoverSapHanaDatabasesInput.
- Returns AsyncRequestStatus.
### configurerestore
Prepares a target SAP HANA database for a system copy restore by sending it the source database's metadata; undo with unconfigureSapHanaRestore. Returns the async request; track it with jobInfo (type SAP_HANA_DATABASE, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type ConfigureSapHanaRestoreInput.
- Returns AsyncRequestStatus.
### createondemandbackup
Starts an on-demand full backup of a SAP HANA database, optionally kept under a given SLA Domain; for differential or incremental backups use createOnDemandSapHanaDataBackup. Returns the async request; track it with jobInfo (type SAP_HANA_DATABASE, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type CreateOnDemandSapHanaBackupInput.
- Returns AsyncRequestStatus.
### createondemanddatabackup
Starts an on-demand full, differential or incremental backup of a SAP HANA database, on Rubrik cluster version 9.4 or later. For a full backup on an older cluster use createOnDemandSapHanaBackup. Returns the async request; jobInfo (type SAP_HANA_DATABASE) can track only a full backup, not a differential or incremental one.

- There is a single argument of type CreateOnDemandSapHanaDataBackupInput.
- Returns AsyncRequestStatus.
### createondemandstoragesnapshot
Starts an on-demand storage snapshot of a SAP HANA system, optionally kept under a given SLA Domain; restore it with restoreSapHanaSystemStorage. Returns the async request.

- There is a single argument of type CreateOnDemandSapHanaStorageSnapshotInput.
- Returns AsyncRequestStatus.
### createsystemrefresh
Refreshes a SAP HANA system's metadata, such as its databases and hosts, from the Rubrik cluster. Returns the async request; track it with jobInfo (type SAP_HANA_SYSTEM, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type CreateSapHanaSystemRefreshInput.
- Returns AsyncRequestStatus.
### deletedbsnapshot
Delete a particular full snapshot of a SAP HANA database

Supported in v5.3+
Initiates a request to delete a particular full snapshot of a SAP HANA database. If the log retention period for the database is still in effect, the snapshot will be deleted when the log retention period ends.

- There is a single argument of type DeleteSapHanaDbSnapshotInput.
- Returns ResponseSuccess.
### deletesystem
Removes a SAP HANA system from its Rubrik cluster. Returns the async request; track it with jobInfo (type SAP_HANA_SYSTEM, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type DeleteSapHanaSystemInput.
- Returns AsyncRequestStatus.
### expiredownloadedsnapshots
Expires a SAP HANA database's downloaded data and log snapshots, optionally only logs or only those taken within a time range. Returns the async request.

- There is a single argument of type ExpireDownloadedSapHanaSnapshotsInput.
- Returns AsyncRequestStatus.
### patchsystem
Updates a SAP HANA system's settings, such as hosts, instance number, SID, credentials, authentication type, SSL settings, and backup trigger type. On Rubrik cluster versions before 9.0 it sets only the system's SLA Domain.

- There is a single argument of type PatchSapHanaSystemInput.
- Returns PatchSapHanaSystemReply.
### recoverdatabasetofullbackup
Recovers a SAP HANA database to a full backup. Returns the async request; track it with jobInfo (type SAP_HANA_DATABASE, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type RecoverSapHanaDatabaseToFullBackupInput.
- Returns AsyncRequestStatus.
### recoverdatabasetopointintime
Recovers a SAP HANA database to a point in time within its recoverable ranges (see sapHanaRecoverableRanges). Returns the async request; track it with jobInfo (type SAP_HANA_DATABASE, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type RecoverSapHanaDatabaseToPointInTimeInput.
- Returns AsyncRequestStatus.
### restoresystemstorage
Restores a SAP HANA system's storage from a storage snapshot taken by createOnDemandSapHanaStorageSnapshot. Returns the async request.

- There is a single argument of type RestoreSapHanaSystemStorageInput.
- Returns AsyncRequestStatus.
### unconfigurerestore
Clears the system copy restore configuration that configureSapHanaRestore set on a target SAP HANA database. Returns the async request; track it with jobInfo (type SAP_HANA_DATABASE, requestId = the returned id, clusterUuid = the cluster's UUID).

- There is a single argument of type UnconfigureSapHanaRestoreInput.
- Returns AsyncRequestStatus.
