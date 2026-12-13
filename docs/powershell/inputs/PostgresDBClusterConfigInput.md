### PostgresDBClusterConfigInput
Supported in v9.2+
PostgreSQL database cluster configuration.

- systemUsername: System.String
  - Supported in v9.2+
v9.2-v9.6: Username for accessing the OS user.
v9.7: OS user that runs PostgreSQL. Required when adding a cluster on a Linux host, unless every HA replica sets its own username. Not used for Windows hosts, where the agent authenticates with the database role in loginInfo. Omitting it on update keeps the stored value.
- loginInfo: PostgresLoginInfoInput
  - Supported in v9.2+
- discoveryInfo: DiscoverableInputInput
  - Required. Supported in v9.2+
- haClusterConfig: PostgresHaClusterConfigInput
  - Supported in v9.6+
Optional HA cluster configuration for multi-host setups.
