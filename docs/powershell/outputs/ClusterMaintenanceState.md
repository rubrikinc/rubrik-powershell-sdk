### ClusterMaintenanceState
Per-cluster summary of a maintenance mode session, as RSC last observed it.

- clusterUuid: System.String
  - Unique ID for a cluster.
- status: MaintenanceModeSessionStatus
  - Status of the session.
- mode: MaintenanceModeType
  - Shape of the session.
- inProgressNodeId: System.String
  - ID of the node currently in maintenance mode.
- completedNodeCount: System.Int32
  - Number of nodes already maintained and returned to service in the session.
- totalNodeCount: System.Int32
  - Number of nodes covered by the session.
- createdAt: DateTime
  - Time at which the session was created.
- lastObservedAt: DateTime
  - Time at which RSC last observed this cluster's maintenance mode state.
- clusterName: System.String
  - Name of the cluster.
- inProgressNodeStage: MaintenanceModeNodeStage
  - Where the node currently in maintenance mode is in its maintenance cycle.
