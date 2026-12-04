# New-RscMutationManagedVolume
## Subcommands
### add
Starts an asynchronous job that creates a Managed Volume on the given Rubrik cluster, and returns the job's request status with a summary of the new Managed Volume. Requires Rubrik CDM 7.0 or later.

- There is a single argument of type AddManagedVolumeInput.
- Returns AddManagedVolumeReply.
### beginsnapshot
Opens a Managed Volume for writes and starts a snapshot; everything written until endManagedVolumeSnapshot is called becomes part of it. Requires Rubrik CDM 7.0 or later.

- There is a single argument of type BeginManagedVolumeSnapshotInput.
- Returns BeginManagedVolumeSnapshotReply.
### delete
Deletes a Managed Volume and starts a job to unexport its shares, returning that job's status. Its snapshots are kept as relics unless preserveSnapshots is false. Requires Rubrik CDM 7.0 or later.

- There is a single argument of type DeleteManagedVolumeInput.
- Returns DeleteManagedVolumeReply.
### deletesnapshotexport
Starts an asynchronous job that deletes an exported Managed Volume snapshot, identified by the export's ID, and returns the job's request status. Requires Rubrik CDM 7.0 or later.

- There is a single argument of type DeleteManagedVolumeSnapshotExportInput.
- Returns AsyncRequestStatus.
### downloadfiles
Starts a job to download files and folders from a Managed Volume snapshot as a ZIP file, and returns the job's request status. Requires Rubrik CDM 5.0 or later.

- There is a single argument of type DownloadManagedVolumeFilesInput.
- Returns AsyncRequestStatus.
### downloadfilessnapshotfromarchivallocation
Starts a job to download one or more files or folders from a Managed Volume snapshot stored at an archival location, and returns the job's request status. Requires Rubrik CDM 8.0 or later.

- There is a single argument of type CreateMVDownloadFilesFromArchivalLocationJobInput.
- Returns AsyncRequestStatus.
### downloadfromlocation
Starts a job to download a Managed Volume snapshot from a replication target or archival location when it is not stored on this Rubrik cluster, and returns the job's request status. Set an SLA Domain in downloadConfig to control how long the downloaded snapshot is kept. Requires Rubrik CDM 7.0 or later. CDM 7.0 to 8.1 supports replication targets only; CDM 9.0 or later also supports remote targets.

- There is a single argument of type DownloadManagedVolumeFromLocationInput.
- Returns AsyncRequestStatus.
### endsnapshot
Closes a Managed Volume for writes and creates a snapshot of everything written since beginManagedVolumeSnapshot. Optionally delay the close, pass the owner ID used at the start, or set an SLA Domain, which makes it an on-demand snapshot. Requires Rubrik CDM 7.0 or later.

- There is a single argument of type EndManagedVolumeSnapshotInput.
- Returns EndManagedVolumeSnapshotReply.
### exportsnapshot
Starts a job that exports a Managed Volume snapshot as an NFS or SMB share and returns the job's request status. To also mount the export on a host, use exportSlaManagedVolumeSnapshot. Requires Rubrik CDM 5.0 or later.

- There is a single argument of type ExportManagedVolumeSnapshotInput.
- Returns AsyncRequestStatus.
### resize
Starts a job that increases a Managed Volume's size and returns the job's request status. A Managed Volume cannot be made smaller. Requires Rubrik CDM 5.3 or later.

- There is a single argument of type ResizeManagedVolumeInput.
- Returns AsyncRequestStatus.
### takeondemandsnapshot
Starts an on-demand snapshot of an SLA Managed Volume and returns the job's request status. Optionally set an SLA Domain to control how long the snapshot is kept. Requires Rubrik CDM 5.3 or later.

- There is a single argument of type TakeManagedVolumeOnDemandSnapshotInput.
- Returns AsyncRequestStatus.
### update
Changes a Managed Volume's name, SLA Domain, size (increase only), share access settings, or backup script settings, and returns the updated Managed Volume summary.

- There is a single argument of type UpdateManagedVolumeInput.
- Returns UpdateManagedVolumeReply.
