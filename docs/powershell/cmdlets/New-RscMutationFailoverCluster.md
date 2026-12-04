# New-RscMutationFailoverCluster
## Subcommands
### bulkdelete
Deletes the given host failover clusters. Existing snapshots are kept by default, set preserveSnapshots to false to delete them.

- There is a single argument of type BulkDeleteFailoverClusterInput.
- Returns ResponseSuccess.
### bulkdeleteapp
Deletes the given failover cluster apps from a Rubrik cluster. Existing snapshots are kept by default, set preserveSnapshots to false to delete them.

- There is a single argument of type BulkDeleteFailoverClusterAppInput.
- Returns ResponseSuccess.
### create
Creates a host failover cluster from a group of Windows or Linux hosts on a Rubrik cluster, optionally assigning an SLA Domain, and returns its details.

- There is a single argument of type CreateFailoverClusterInput.
- Returns CreateFailoverClusterReply.
### createapp
Creates an app on a host failover cluster so it can be protected, and returns its details.

- There is a single argument of type CreateFailoverClusterAppInput.
- Returns CreateFailoverClusterAppReply.
### delete
Deletes a host failover cluster. Existing snapshots are kept by default, set preserveSnapshots to false to delete them.

- There is a single argument of type DeleteFailoverClusterInput.
- Returns ResponseSuccess.
### deleteapp
Deletes a failover cluster app. Existing snapshots are kept by default, set preserveSnapshots to false to delete them.

- There is a single argument of type DeleteFailoverClusterAppInput.
- Returns ResponseSuccess.
### update
Changes a host failover cluster's name, hosts, or SLA Domain.

- There is a single argument of type UpdateFailoverClusterInput.
- Returns UpdateFailoverClusterReply.
### updateapp
Changes a failover cluster app's name, cluster, source, or SLA Domain.

- There is a single argument of type UpdateFailoverClusterAppInput.
- Returns UpdateFailoverClusterAppReply.
