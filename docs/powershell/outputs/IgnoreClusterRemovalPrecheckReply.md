### IgnoreClusterRemovalPrecheckReply
Information regarding the ability to ignore cluster removal prechecks.

- isDisconnected: System.Boolean
  - Whether the cluster is disconnected.
- lastConnectionTime: DateTime
  - The time when the cluster was last found to be connected.
- ignorePrecheckTime: DateTime
  - Timestamp when the cluster removal precheck can be ignored: the last
connection time plus the removal grace period. The grace period is 1 day
when a quorum authorization policy covers the cluster's removal, and 3
days otherwise.
- canIgnorePrecheck: System.Boolean
  - Specifies whether the cluster removal precheck can be ignored.
- isAirGapped: System.Boolean
  - Specifies whether the cluster is air-gapped.
