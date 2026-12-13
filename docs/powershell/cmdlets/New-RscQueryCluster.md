# New-RscQueryCluster
## Subcommands
### areclusteralertspaused
Returns whether alert notifications are paused for a Rubrik cluster, as set by pauseClusterAlerts and unpauseClusterAlerts. Returns false, not an error, for a cluster that was never paused or is unknown.

- There is a single argument of type AreClusterAlertsPausedInput.
- Returns System.Boolean.
### canignoreclusterremovalprechecks
Specifies if the cluster can ignore cluster removal prechecks.

- There is a single argument of type System.String.
- Returns IgnoreClusterRemovalPrecheckReply.
### cdmclusterconfignamespaces
Lists distinct configuration namespaces for a cluster, scoped to either
global or local configuration. Powers the namespace filter dropdown shared
by the global and local configuration lists.

- There are 3 arguments.
    - clusterUuid - System.String: Cluster UUID whose namespaces are listed.
    - configType - CdmConfigType: Whether to list GLOBAL or LOCAL namespaces.
    - searchTerm - System.String: Optional substring filter on namespace name.
- Returns list of CdmConfigNamespaces.
### cdmclusterglobalconfigparams
Lists CDM global (cluster-wide) configuration parameters for a cluster,
paginated. Powers the RSC Settings > Cluster > CONFIGURATION global list.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - clusterUuid - System.String: Cluster UUID whose global config parameters are listed.
    - filters - CdmGlobalConfigFilter: Optional search/state/namespace filters.
- Returns CdmGlobalConfigParamConnection.
### cdmclusterlocalconfigparams
Lists CDM local (per-node) configuration parameters for a cluster,
paginated. Each parameter group carries its per-node values nested inline.
Powers the RSC Settings > Cluster > CONFIGURATION local list.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - clusterUuid - System.String: Cluster UUID whose local config parameters are listed.
    - filters - CdmLocalConfigFilter: Optional search/state/node/namespace filters.
- Returns CdmLocalConfigParamConnection.
### cdmclusternodes
Lists nodes of a cluster, paginated. Powers the node filter dropdown for
the local configuration list.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - clusterUuid - System.String: Cluster UUID whose nodes are listed.
    - searchTerm - System.String: Optional substring filter on node id or name.
- Returns CdmClusterNodeConnection.
### checkclusterrusupport
Check if a cluster supports Rolling Upgrade (RU) based on its workload types.

- There is a single argument of type System.String.
- Returns CheckClusterRuSupportReply.
### cloudclusterinstanceproperties
Retrieves instance properties.

- There is a single argument of type InstancePropertiesReq.
- Returns InstancePropertiesReply.
### cloudclusternodesinstanceproperties
Get instance properties of cluster nodes.

- There is a single argument of type ClusterNodesInstancePropertiesReq.
- Returns ClusterNodesInstancePropertiesReply.
### cloudclusterrecoveryvalidation
Validate if a Cloud Cluster can be recovered.

- There is a single argument of type System.String.
- Returns ValidationRecoveryReply.
### clouddirectclusterendpoints
Endpoints used by the NAS cloud direct clusters.

- There is a single argument of type System.String.
- Returns ClusterEndpoints.
### clouddirectclusterlambdaconfig
Query Cloud Direct NAS clusters for Threat Monitoring.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ClusterFilterInput: Filter by cluster.
    - sortOrder - SortOrder: Cluster sort order.
    - sortBy - ClusterSortByEnum: Sort clusters by field.
- Returns ThreatHuntCloudDirectClusterConnection.
### cluster
A cluster object.

- There is a single argument of type System.String.
- Returns Cluster.
### clusterlist
List all clusters across all product types.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ClusterFilterInput: Filter by cluster.
    - sortOrder - SortOrder: Cluster sort order.
    - sortBy - ClusterSortByEnum: Sort clusters by field.
- Returns ClusterConnection.
### computeclusterstatus
Get details for the compute cluster

Supported in v5.1+
Get details for the compute cluster.

- There is a single argument of type GetComputeClusterInput.
- Returns ComputeClusterDetail.
### connected
Lists the Rubrik clusters connected to the caller's account that the caller can view. Only on-premises Rubrik clusters are supported.

- There is a single argument of type ClusterTypeEnum.
- Returns list of DataLocationSupportedClusters.
### count
Count Rubrik clusters grouped by status.

- There are 2 arguments.
    - filter - ClusterFilterInput: Filter by cluster.
    - separateSharedClusters - System.Boolean: When true and the MSP multi-account registration feature flag is
enabled, clusters assigned by a parent account are counted in assignedByParentAccountClusters
instead of the health-status buckets.
- Returns CountClustersReply.
### defaultgateway
Get current default gateway

Supported in v5.0+
Get current default gateway.

- There is a single argument of type GetDefaultGatewayInput.
- Returns InternalGetDefaultGatewayResponse.
### dns
Rubrik cluster DNS information.

- There is a single argument of type System.String.
- Returns ClusterDnsReply.
### encryptioninfo
Filter clusters by encryption information.

- There are 10 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - clusterName - System.String: The prefix of the name of the Rubrik cluster.
    - encryptionStatusFilter - list of ClusterEncryptionStatusFilters: The encryption status of the Rubrik cluster.
    - keyProtection - list of ClusterKeyProtections: The key type used for the most recent key rotation.
    - clusters - list of System.Strings: The IDs of the Rubrik clusters to select.
    - encryptionTypes - list of ClusterEncryptionTypes: The types of encryption.
- Returns ClusterEncryptionInfoConnection.
### exocomputegetclusterconnectioninfo
Obtains the YAML file needed to connect a customer-managed cluster to RSC.

- There is a single argument of type ExocomputeGetClusterConnectionInput.
- Returns ExocomputeGetClusterConnectionInfoReply.
### floatingips
Get a list of a cluster's always-available Ips

Supported in v5.0+
Get a list of a cluster's always-available Ips.

- There is a single argument of type GetClusterIpsInput.
- Returns InternalGetClusterIpsResponse.
### fusioncompute
Summary of a FusionCompute cluster.

- There is a single argument of type System.String.
- Returns FusionComputeCluster.
### fusioncomputeclusters
Summary of all FusionCompute clusters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of Filters: Hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns FusionComputeClusterConnection.
### fusioncomputeclustersandhosts
Summary of all FusionCompute clusters and hosts.

- There are 8 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of Filters: Hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - typeFilter - list of HierarchyObjectTypeEnums: Types of objects to include.
- Returns CdmHierarchyObjectConnection.
### fusioncomputerecoverableclustersandhosts
Summary of all FusionCompute clusters and hosts that the user can recover to.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - list of Filters: Hierarchy object filter.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns CdmHierarchyObjectConnection.
### getcdmreleasedetailsforclusterfromsupportportal
Get CDM release details from support portal for a given list of clusters.

- There are 7 arguments.
    - listClusterUuid - list of System.Strings: Specifies the list of cluster UUIDs.
    - filterVersion - System.String: Prefix filter for available versions.
    - fetchLinks - System.Boolean: Retrieves version details.
    - filterUpgradeable - System.Boolean: Filters for the available upgrade versions.
    - shouldShowAll - System.Boolean: Shows all versions.
    - filterAfterSource - System.Boolean: Filter to include only the versions released after the source version.
    - sortOrder - SortOrder: Sorts the order of results.
- Returns CdmUpgradeReleaseDetailsFromSupportPortalReply.
### getgroupcountbycdmclusterstatus
Counts of Rubrik clusters, grouped by CDM cluster status, with the total
number of clusters.

- The getgroupcountbycdmclusterstatus subcommand takes no arguments.
- Returns GroupCountListWithTotal.
### groupbylist
Get a paginated list of groups for clusters, grouped by the specified field.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - groupBy - ClusterGroupByEnum: Group by field.
    - filter - ClusterFilterInput: Filter by cluster.
    - timezoneOffset - System.Single: Offset based on the customer timezone.
- Returns ClusterGroupByConnection.
### imageclassificationclusterconfigs
Retrieves image classification configurations for the specified Rubrik
clusters.

- There is a single argument of type list of System.Strings.
- Returns GetImageClassificationClusterConfigsReply.
### inmaintenancemode
Lists the Rubrik clusters that currently have a maintenance mode session.

- There are 5 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - clusterUuids - list of System.Strings: Cluster UUIDs to restrict the results to. Omit to cover every registered cluster.
- Returns ClusterMaintenanceStateConnection.
### ipmi
Get IPMI details

Supported in v5.0+
get IPMI details of availability and enabled access in the cluster.

- There is a single argument of type GetIpmiInput.
- Returns ModifyIpmiReply.
### ipv6mode
Rubrik cluster IPv6 mode.

- There is a single argument of type ClusterIpv6ModeInput.
- Returns ClusterIpv6ModeReply.
### iscloudclusterdiskupgradeavailable
Check if an upgrade is available for cloud cluster disks.

- There is a single argument of type IsCloudClusterDiskUpgradeAvailableInput.
- Returns IsCloudClusterDiskUpgradeAvailableReply.
### isremoveclustertprconfigured
Check if Remove Cluster Authorization policy is set on the  cluster.

- There is a single argument of type System.String.
- Returns System.Boolean.
### istotpacknecessary
Checks whether acknowledgement of the Time-based, One-Time Password (TOTP) mandate is required for upgrading the Rubrik cluster version.

- There is a single argument of type System.String.
- Returns System.Boolean.
### licensesforclusterproductsummary
Information about licenses for a specific cluster product, grouped by the product type.

- There is a single argument of type LicensesForClusterProductSummaryInput.
- Returns LicensesForClusterProductReply.
### list
List of the available cluster objects.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ClusterFilterInput: Filter by cluster.
    - sortOrder - SortOrder: Cluster sort order.
    - sortBy - ClusterSortByEnum: Sort clusters by field.
- Returns ClusterConnection.
### maintenancemodestatus
Retrieves the maintenance mode session state of a Rubrik cluster.

- There is a single argument of type System.String.
- Returns ClusterMaintenanceModeStatusReply.
### missing
All missing clusters from the account.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - connectionStatus - MissingClusterConnectionStatus: Rubrik cluster connection status.
    - isExcluded - System.Boolean: Rubrik cluster exclusion status.
- Returns MissingClusterConnection.
### networkinterfaces
Get network interfaces for a Rubrik Cluster cluster

Supported in v5.0+
Retrieves network interfaces(including VLANs) on bond0/bond1.

- There is a single argument of type GetNetworkInterfaceInput.
- Returns NetworkInterfaceListResponse.
### nodes
Get list of nodes in this Rubrik cluster

Supported in v5.0+
Returns the list of all Rubrik nodes.

- There is a single argument of type GetNodesInput.
- Returns NodeStatusListResponse.
### ntpservers
Get NTP Servers

Supported in v5.0+
Retrieve a list of the NTP servers assigned to the Rubrik cluster. Encryption keys are not reported.

- There is a single argument of type GetClusterNtpServersInput.
- Returns NtpServerConfigurationListResponse.
### operationjobprogress
Get updates on the job progress of the Rubrik cluster operation.

- There is a single argument of type ClusterOperationJobProgressInput.
- Returns ClusterOperationJobProgress.
### postgresdbclusterasyncrequeststatus
Get the status of a PostgreSQL database cluster job request

Supported in v9.2+
Get details about a PostgreSQL database cluster-related request, which includes the status of the cluster-related job.

- There are 2 arguments.
    - clusterUuid - System.String: UUID of the Rubrik cluster.
    - id - System.String: ID of the asynchronous request.
- Returns AsyncRequestStatus.
### postgresdbclusterlivemounts
Returns Live Mounts for PostgreSQL database clusters.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filters - list of KosmosWorkloadLiveMountFilterInputs: Optional client-supplied filters.
    - sortBy - KosmosWorkloadLiveMountSortByInput: Optional sort parameters.
- Returns KosmosWorkloadLiveMountConnection.
### postgresqldb
Details of a PostgreSQL database cluster for a given FID.

- There is a single argument of type System.String.
- Returns PostgreSQLDbCluster.
### postgresqldbclusters
Returns a connection of filtered PostgreSQL database clusters based on
specific filters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - HierarchySortByField: Sort hierarchy objects according to the hierarchy field.
    - sortOrder - SortOrder: Sorts the order of results.
    - filter - list of Filters: Hierarchy object filter.
- Returns PostgreSQLDbClusterConnection.
### proxy
Rubrik cluster proxy information.

- There is a single argument of type System.String.
- Returns ClusterProxyReply.
### radarclusterlist
Returns a paginated list of Rubrik CDM clusters.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ClusterFilterInput: Filter by cluster.
    - sortOrder - SortOrder: Cluster sort order.
    - sortBy - ClusterSortByEnum: Sort clusters by field.
- Returns ClusterConnection.
### reclaimableclusterstats
Get reclaimable cluster stats data for multiple clusters.
This RPC aggregates storage data from unmanaged_objects table
and cluster stats.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - filter - ReclaimableClusterStatsFilterInput: Filter criteria for clusters.
    - sortBy - ReclaimableClusterStatsSortBy: Field to sort results by.
    - sortOrder - SortOrder: Sort order (ascending or descending).
- Returns ReclaimableClusterStatsDataConnection.
### refs
Returns the list of cluster UUID to name mapping for an org.

- There are 4 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
- Returns ClusterRefsConnection.
### registrationproductinfo
Info about the cluster product types the user is entitled to.

- The registrationproductinfo subcommand takes no arguments.
- Returns ClusterRegistrationProductInfoType.
### replicationtargets
Lists the replication target clusters for a source Rubrik cluster.

- There is a single argument of type System.String.
- Returns list of ClusterReplicationTargets.
### routes
Rubrik cluster routes information.

- There is a single argument of type System.String.
- Returns ClusterRoutesReply.
### totpackstatus
Checks whether acknowledgement of the Time-based, One-Time Password (TOTP) mandate is required for upgrading the Rubrik cluster version.

- There is a single argument of type list of System.Strings.
- Returns list of System.Booleans.
### typelist
Counts of Rubrik clusters, grouped by cluster type.

- The typelist subcommand takes no arguments.
- Returns list of GroupCounts.
### validateclusterlicensecapacity
Information about cluster license capacity validations.

- There is a single argument of type ValidateClusterLicenseCapacityInput.
- Returns ClusterLicenseCapacityValidations.
### vlans
Rubrik cluster VLAN information.

- There is a single argument of type GetVlanInput.
- Returns VlanConfigListResponse.
### webcertsandipmis
Get web server certificate and IPMI details for multiple clusters.

- There is a single argument of type BulkClusterWebCertAndIpmiInput.
- Returns list of ClusterWebCertAndIpmis.
### windows
A Windows Cluster.

- There is a single argument of type System.String.
- Returns WindowsCluster.
### withupgradesinfo
Returns Rubrik clusters with upgrade information.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - upgradeFilter - CdmUpgradeInfoFilterInput: Filter by cluster upgrade information.
    - sortOrder - SortOrder: Cluster sort order.
    - sortBy - UpgradeInfoSortByEnum: sort upgradeInfo by field
- Returns ClusterConnection.
