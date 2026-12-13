### MaintenanceModeSessionStatus
Status of a maintenance mode session on a Rubrik cluster.

- MAINTENANCE_MODE_SESSION_STATUS_NONE - The cluster has no maintenance mode session.
- MAINTENANCE_MODE_SESSION_STATUS_SCHEDULED - The session is scheduled to start at a future time.
- MAINTENANCE_MODE_SESSION_STATUS_RUNNING - The session is in progress.
- MAINTENANCE_MODE_SESSION_STATUS_PAUSED - The session stopped before completing all nodes and is awaiting operator action.
- MAINTENANCE_MODE_SESSION_STATUS_COMPLETED - Every node in the session was maintained and returned to service.
- MAINTENANCE_MODE_SESSION_STATUS_FAILED - The session ended because an operation failed.
- MAINTENANCE_MODE_SESSION_STATUS_CANCELLED - The session was cancelled by an operator.
