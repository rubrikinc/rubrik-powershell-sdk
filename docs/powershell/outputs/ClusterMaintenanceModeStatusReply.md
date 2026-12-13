### ClusterMaintenanceModeStatusReply
Maintenance mode session state of a cluster.

- status: MaintenanceModeSessionStatus
  - Status of the session.
- mode: MaintenanceModeType
  - Shape of the session.
- inProgressNodeId: System.String
  - ID of the node currently in maintenance mode.
- pendingNodeIds: list of System.Strings
  - IDs of the nodes still to be maintained in the session.
- completedNodeIds: list of System.Strings
  - IDs of the nodes already maintained and returned to service in the session.
- errorMessage: System.String
  - Reason the session failed or paused.
- createdAt: DateTime
  - Time at which the session was created.
- enteredAt: DateTime
  - Time at which the node currently in maintenance mode entered maintenance.
- endedAt: DateTime
  - Time at which the session reached a terminal status.
- exitTime: DateTime
  - Time at which the node currently in maintenance mode is automatically returned to service.
- inProgressNodeStage: MaintenanceModeNodeStage
  - Where the node currently in maintenance mode is in its maintenance cycle.
- message: System.String
  - Latest status message of the session, such as the step the node currently in
maintenance mode is on.
