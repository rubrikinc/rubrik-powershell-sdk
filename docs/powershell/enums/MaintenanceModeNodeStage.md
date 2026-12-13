### MaintenanceModeNodeStage
Where the node in progress is in its maintenance cycle.

- NODE_STAGE_UNSPECIFIED - No node is in progress, or the stage is not known.
- NODE_STAGE_PRECHECKS - The cluster is checking that the node can be taken offline.
- NODE_STAGE_QUIESCING - The node is waiting for the jobs running on it to finish.
- NODE_STAGE_ENTERING_MAINTENANCE - The node is being placed into maintenance mode.
- NODE_STAGE_IN_MAINTENANCE - The node is in maintenance mode.
- NODE_STAGE_RESTARTING_SERVICES - The node's services are restarting as it returns to service.
- NODE_STAGE_VERIFYING_NODE - The cluster is verifying that the node is healthy after returning to service.
- NODE_STAGE_EXITING_MAINTENANCE - The node is being returned to service.
- NODE_STAGE_UNDOING - The cluster is reverting a failed attempt to place the node into maintenance mode.
