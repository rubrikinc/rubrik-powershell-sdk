# New-RscMutationSnapshot
## Subcommands
### batchquarantine
Batch quarantine snapshots.

- There is a single argument of type BatchQuarantineSnapshotInput.
- Returns BatchQuarantineSnapshotReply.
### batchreleasefromquarantine
Release snapshots from quarantine.

- There is a single argument of type BatchReleaseFromQuarantineSnapshotInput.
- Returns BatchReleaseFromQuarantineSnapshotReply.
### bulktierexistings
Starts a job on a Rubrik cluster (version 6.0 or later) that tiers existing snapshots of the given objects to cold storage. When no archival location is given, snapshots of protected objects are tiered in the archival location of their SLA Domain, and snapshots of relics and unprotected objects are tiered in all archival locations. Returns the status of the asynchronous request.

- There is a single argument of type BulkTierExistingSnapshotsInput.
- Returns AsyncRequestStatus.
### createdomaincontroller
Starts an on-demand snapshot of an Active Directory domain controller; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type CreateDomainControllerSnapshotInput.
- Returns AsyncRequestStatus.
### createdownloadforvolumegroup
Creates a download from archival request

Supported in v5.0+
Download a snapshot from archival.

- There is a single argument of type CreateDownloadSnapshotForVolumeGroupInput.
- Returns AsyncRequestStatus.
### createfileset
Starts an on-demand backup of a fileset; poll the returned request ID with filesetRequestStatus.

- There is a single argument of type CreateFilesetSnapshotInput.
- Returns AsyncRequestStatus.
### createondemandmysqldbinstance
Create an on-demand snapshot for the MySQL instance

Supported in v9.5+
Initiates a job to take an on-demand snapshot of a specified MySQL instance. You can use the GET /mysqldb/instance/request/{id} endpoint to monitor the progress of the job.

- There is a single argument of type CreateOnDemandMysqldbInstanceSnapshotV2Input.
- Returns AsyncRequestStatus.
### createpurestorageprotectiongroup
Initiate an on-demand snapshot for a Pure Storage protection group

Supported in v9.6+
Creates an on-demand snapshot request for the specified Pure Storage protection group.

- There is a single argument of type CreatePureStorageProtectionGroupSnapshotInput.
- Returns AsyncRequestStatus.
### createvapps
Create vApp Snapshots.

- There is a single argument of type CreateVappSnapshotsInput.
- Returns CreateVappSnapshotsReply.
### deletecloudworkloadsnapshot
Deletes the Rubrik Security Cloud on-demand snapshot by ID.

- There is a single argument of type DeleteCloudWorkloadSnapshotInput.
- Returns System.Boolean.
### deletefilesetsnapshots
Deletes the snapshots of a fileset. Snapshots under a retention lock or legal hold are kept in whole or in part. The request fails, and nothing is deleted, if the fileset has an SLA Domain (including one inherited from its host), or if a snapshot is in a read-only location or on an archival location whose immutability lock has not expired.

- There is a single argument of type DeleteFilesetSnapshotsInput.
- Returns ResponseSuccess.
### deleteokta
DeleteOktaSnapshot deletes an Okta snapshot.

- There is a single argument of type DeleteOktaSnapshotInput.
- Returns System.String.
### deletes
DeleteSnapshots deletes the specified snapshots of a single object at all
the provided location IDs.

- There is a single argument of type DeleteSnapshotsInput.
- Returns System.String.
### deletesofobjects
DeleteSnapshotsOfObjects deletes all the snapshots of the specified
objects from the provided location IDs.

- There is a single argument of type DeleteSnapshotsOfObjectsInput.
- Returns System.String.
### deletesofunmanagedobjects
Deletes all the snapshots of the unmanaged objects in the request.

- There is a single argument of type DeleteSnapshotsOfUnmanagedObjectsInput.
- Returns RequestSuccess.
### deleteunmanageds
Deletes the snapshots of an unmanaged object using the object IDs.

- There is a single argument of type DeleteUnmanagedSnapshotsInput.
- Returns RequestSuccess.
### exportfusioncompute
Export a FusionCompute virtual machine

Supported in v9.6+
Export a FusionCompute virtual machine from a snapshot.

- There is a single argument of type ExportFusionComputeSnapshotInput.
- Returns AsyncRequestStatus.
### exportproxmoxvm
Export a Proxmox virtual machine

Supported in v9.5+
Export an Proxmox virtual machine from a snapshot.

- There is a single argument of type ExportProxmoxVmSnapshotInput.
- Returns AsyncRequestStatus.
### exportpurestorageprotectiongroup
Export a Pure Storage protection group snapshot.

Supported in v9.6
Export a Pure Storage protection group from a snapshot.

- There is a single argument of type ExportPureStorageProtectionGroupSnapshotInput.
- Returns AsyncRequestStatus.
### filesetdownloadfiles
Starts a job that packages files and folders from a fileset snapshot into a ZIP file for download; poll the returned request ID with filesetRequestStatus to get the download link.

- There is a single argument of type FilesetDownloadSnapshotFilesInput.
- Returns AsyncRequestStatus.
### filesetexportfiles
Starts a job that exports files or folders from a fileset snapshot to a destination host; poll the returned request ID with filesetRequestStatus.

- There is a single argument of type FilesetExportSnapshotFilesInput.
- Returns AsyncRequestStatus.
### recoverglueicebergtable
Schedules an on-demand job to recover a Glue Iceberg table snapshot.
Only in-place recovery (into a branch on the source table) is supported
today.

- There is a single argument of type RecoverGlueIcebergTableSnapshotInput.
- Returns RecoverGlueIcebergTableSnapshotReply.
### recovers3tablesicebergtable
Starts a job that recovers an Amazon S3 Tables Iceberg table from a
snapshot. Returns the job ID.

- There is a single argument of type RecoverS3TablesIcebergTableSnapshotInput.
- Returns RecoverS3TablesIcebergTableSnapshotReply.
### requestpurestorageprotectiongroupforcefull
Request a full snapshot for the next backup job of a Pure Storage protection group

Supported in v9.6+
Request a full snapshot to be taken for the next backup job of a Pure Storage protection group.

- There is a single argument of type RequestPureStorageProtectionGroupForceFullSnapshotInput.
- Returns RequestPureStorageProtectionGroupForceFullSnapshotReply.
### restoredomaincontroller
Starts a job that restores Active Directory snapshots to their domain controllers or to alternate hosts; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type RestoreDomainControllerSnapshotInput.
- Returns AsyncRequestStatus.
### restorefilesfromfusioncompute
Recover files from a snapshot of FusionCompute

Supported in v9.6+
Recover files from a snapshot of a FusionCompute virtual machine.

- There is a single argument of type RestoreFilesFromFusionComputeSnapshotInput.
- Returns AsyncRequestStatus.
### restoreopenstackvmfiles
Restore files from an OpenStack virtual machine snapshot

Supported in v9.5+
Start an asynchronous job to restore files and folders from a specified OpenStack virtual machine snapshot to the source virtual machine or a different target virtual machine.

- There is a single argument of type RestoreOpenstackVmSnapshotFilesInput.
- Returns AsyncRequestStatus.
### restorevolumegroupfiles
Restore files from the Volume Group snapshot

Supported in v5.0+
Restore files to the original host.

- There is a single argument of type RestoreVolumeGroupSnapshotFilesInput.
- Returns AsyncRequestStatus.
### startec2instanceexportjob
Starts a job that exports an EC2 instance snapshot to a new EC2
instance, optionally in another AWS account and region.

- There is a single argument of type StartEc2InstanceSnapshotExportJobInput.
- Returns AsyncJobStatus.
### startrecoverdynamodbjob
Starts a job that recovers a DynamoDB table from a snapshot. Returns the
job ID.

- There is a single argument of type StartRecoverDynamoDBSnapshotJobInput.
- Returns AsyncJobStatus.
### startrecovers3job
Starts a job that recovers an S3 bucket from a snapshot or to a point in
time; pass a snapshot ID or a restore date.

- There is a single argument of type StartRecoverS3SnapshotJobInput.
- Returns AsyncJobStatus.
### takeclouddirect
NAS Cloud Direct on demand snapshot.

- There is a single argument of type TakeCloudDirectSnapshotInput.
- Returns BatchAsyncRequestStatus.
### takeoktaondemand
Takes on-demand snapshots for the provided Okta tenants.

- There are 2 arguments.
    - tenandIds - list of System.Strings: The IDs of the Okta tenants to backup.
    - slaId - System.String: SLA ID to be used for the backup.
- Returns BatchAsyncJobStatus.
### takeondemand
Triggers on-demand snapshots for the specified workloads.
Account and subject contexts are derived from req_ctx inside the handler.

- There is a single argument of type TakeOnDemandSnapshotInput.
- Returns TakeOnDemandSnapshotReply.
### takeondemandsaas
Starts asynchronous on-demand snapshot jobs for one or more SaaS app
workloads. Returns the job and taskchain IDs for each snapshot that was
started, and an error for each workload whose snapshot could not be
started.

- There is a single argument of type TakeOnDemandSaasSnapshotInput.
- Returns TakeOnDemandSaasSnapshotReply.
### takeondemandsync
Triggers synchronous on-demand snapshots for the workloads provided.

- There is a single argument of type TakeOnDemandSnapshotSyncInput.
- Returns TakeOnDemandSnapshotSyncReply.
### takesaasondemand
Takes on-demand snapshots for the provided workloads.

- There is a single argument of type TakeSaasOnDemandSnapshotInput.
- Returns BatchAsyncJobStatus.
### uploaddatabasetoblobstore
Starts a job that uploads a database snapshot to a storage target, such
as an Azure storage container or an S3 bucket, creating the target first
if needed. Only Azure SQL persistent snapshots can go to an Azure storage
account.

- There is a single argument of type UploadDatabaseSnapshotToBlobstoreInput.
- Returns AsyncJobStatus.
### uploadondemand
Starts an on-demand upload of a snapshot to the archival location of an
SLA Domain, and returns the ID of the request on the Rubrik cluster.

- There is a single argument of type UploadSnapshotOnDemandInput.
- Returns UploadSnapshotOnDemandReply.
