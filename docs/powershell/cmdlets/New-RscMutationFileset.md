# New-RscMutationFileset
## Subcommands
### bulkcreate
Creates filesets by applying fileset templates to hosts, one fileset per entry.

- There is a single argument of type BulkCreateFilesetsInput.
- Returns BulkCreateFilesetsReply.
### bulkcreatetemplates
Creates fileset templates on a Rubrik cluster. Each template sets the include, exclude, and exception paths (full paths with wildcards) that a fileset backs up on a host.

- There is a single argument of type BulkCreateFilesetTemplatesInput.
- Returns BulkCreateFilesetTemplatesReply.
### bulkdelete
Deletes the given filesets. Existing snapshots are kept by default, set preserveSnapshots to false to delete them.

- There is a single argument of type BulkDeleteFilesetInput.
- Returns ResponseSuccess.
### bulkdeletetemplate
Deletes the given fileset templates and every fileset created from them. By default (preserveSnapshots true) the existing snapshots are kept as relics, set preserveSnapshots to false to delete them as well.

- There is a single argument of type BulkDeleteFilesetTemplateInput.
- Returns ResponseSuccess.
### bulkgeneratebackupreport
Starts a success and failure report for each of several fileset snapshots. Returns one request status per snapshot, with an error for snapshots that could not start. Each report's status and download link appear in the events for the fileset, not through filesetRequestStatus.

- There is a single argument of type BulkGenerateFilesetBackupReportInput.
- Returns BulkGenerateFilesetBackupReportReply.
### bulkupdatetemplate
Changes the settings of the given fileset templates.

- There is a single argument of type BulkUpdateFilesetTemplateInput.
- Returns BulkUpdateFilesetTemplateReply.
### generatebackupreport
Starts a job that lists the files that succeeded and failed in a fileset backup, as a ZIP file. The job status and download link appear in the events for the fileset, not through filesetRequestStatus.

- There is a single argument of type GenerateFilesetBackupReportInput.
- Returns AsyncRequestStatus.
### recoverfiles
Starts a job that restores files or folders from a fileset snapshot in place, to the source host. Returns an async request, poll its ID with filesetRequestStatus.
On Rubrik clusters running 9.3 or later, CDM marks the internal restore endpoint behind this field as deprecated. To restore to a different host, use filesetExportSnapshotFiles.

- There is a single argument of type FilesetRecoverFilesInput.
- Returns AsyncRequestStatus.
### recoverfilesfromarchivallocation
Starts a job that restores files or folders from a fileset snapshot at an archival location to the source host; poll the returned request ID with filesetRequestStatus.

- There is a single argument of type FilesetRecoverFilesFromArchivalLocationInput.
- Returns AsyncRequestStatus.
### update
Changes a fileset's SLA Domain, forces a full backup, or sets its SnapMirror labels, and returns the updated fileset.

- There is a single argument of type UpdateFilesetInput.
- Returns FilesetDetail.
