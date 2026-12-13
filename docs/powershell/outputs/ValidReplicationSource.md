### ValidReplicationSource
The valid replication source Rubrik cluster-specific information.

- name: System.String
  - Name of the Rubrik cluster.
- uuid: System.String
  - UUID of the Rubrik cluster.
- version: System.String
  - Version of the Rubrik cluster.
- accountName: System.String
  - The account name that the Rubrik cluster is associated with.
- apiVersion: System.String
  - API version of the Rubrik cluster.
- isSharedCluster: System.Boolean
  - Whether the Rubrik cluster is a shared cluster. Unset when the value is
unknown: the account does not report it, the lookup failed, or the
cluster is in another account, for which it is currently always unset.
