### EnterNodeMaintenanceModeInput
Request to place a single node into maintenance mode.

- clusterUuid: System.String
  - Unique ID for a cluster.
- nodeId: System.String
  - ID of the node to place into maintenance mode.
- isDryRun: System.Boolean
  - Whether to evaluate the prechecks without changing any node state.
- shouldSkipQuiesce: System.Boolean
  - True to put the node into maintenance mode without waiting for the jobs
already running on it to finish. Ignored on a dry run.
- shouldSkipPrechecks: System.Boolean
  - True to put the node into maintenance mode without running CDM's
prechecks. Ignored on a dry run.
