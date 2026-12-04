# New-RscMutationActiveDirectory
## Subcommands
### acknowledgeforestrestorefailedhealthchecks
Acknowledges failed health-check steps of a forest recovery job, for recovered domain controllers and for promoted
hosts. Returns whether operation succeeded or not.

- There is a single argument of type AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksInput.
- Returns AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply.
### cancelforestrestore
Cancels a running Active Directory forest recovery job.

- There is a single argument of type StopJobInstanceInput.
- Returns StopJobInstanceReply.
### createdownloadfilesjob
Starts a job that packages files and folders from an Active Directory domain controller snapshot into a ZIP file; track it with activeDirectoryAsyncRequestStatus to get the download link.

- There is a single argument of type CreateActiveDirectoryDownloadFilesJobInput.
- Returns AsyncRequestStatus.
### createlivemount
Starts a job that Live Mounts an Active Directory domain controller snapshot; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type CreateActiveDirectoryLiveMountInput.
- Returns AsyncRequestStatus.
### createunmount
Starts a job that removes a Live Mount of an Active Directory domain controller snapshot; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type CreateActiveDirectoryUnmountInput.
- Returns AsyncRequestStatus.
### modifylivemount
Changes the settings of an existing Live Mount of an Active Directory domain controller snapshot.

- There is a single argument of type ModifyActiveDirectoryLiveMountInput.
- Returns System.String.
### restoreforest
Starts an Active Directory forest recovery job with the full configuration. restoreActiveDirectoryForestV2 takes a
simpler input.

- There is a single argument of type RestoreActiveDirectoryForestInput.
- Returns CreateOnDemandJobReply.
### restoreforestv2
Starts an Active Directory forest recovery job and returns its ID; track it with
activeDirectoryForestRestoreStatus.

- There is a single argument of type RestoreActiveDirectoryForestV2Input.
- Returns RestoreActiveDirectoryForestV2Reply.
### restoreobjects
Starts a job that restores the given Active Directory objects from a domain controller snapshot; track it with activeDirectoryAsyncRequestStatus.

- There is a single argument of type RestoreActiveDirectoryObjectsInput.
- Returns AsyncRequestStatus.
### runforestrestorefailedhealthchecks
Re-runs the failed health checks of a forest recovery job and returns whether the request succeeded.

- There is a single argument of type RunActiveDirectoryForestRestoreFailedHealthChecksInput.
- Returns RunActiveDirectoryForestRestoreFailedHealthChecksReply.
### startsnapshotcomparison
Starts a job that compares two snapshots of a domain controller and returns a session ID; track it with
activeDirectorySnapshotComparisonJobs or activeDirectorySnapshotComparisonJobSummary.

- There is a single argument of type StartActiveDirectorySnapshotComparisonInput.
- Returns StartActiveDirectorySnapshotComparisonReply.
