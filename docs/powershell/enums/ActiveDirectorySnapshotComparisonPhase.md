### ActiveDirectorySnapshotComparisonPhase
Execution phase of a snapshot comparison job.

- ACTIVE_DIRECTORY_SNAPSHOT_COMPARISON_PHASE_UNSPECIFIED - Unspecified phase.
- PREPARING_SNAPSHOTS - Preparing snapshots (downloading archived snapshots or taking on-demand snapshots).
- DRIFT_JOB - Running the snapshot drift comparison job on the domain controller.
- POST_DRIFT_JOB - Post-processing and indexing the comparison results.
