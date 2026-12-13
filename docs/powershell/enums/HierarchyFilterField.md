### HierarchyFilterField
Fields for filtering hierarchy objects.

- IS_ARCHIVED - Filters archived workloads.
- NAME - Filter by name. For an exact match, use NAME_EXACT_MATCH.
- IS_RELIC - Filters workloads that are relics.
- EC2_INSTANCE_ID - Filter by EC2Instance native ID.
- EC2_INSTANCE_NAME - Filter by EC2Instance.name.
- EBS_VOLUME_ID - Filter by EBSVolume native ID.
- EBS_VOLUME_NAME - Filter by EBSVolume.name.
- AWS_REGION - Filter by AWSAccount.aws_region_spec.region, EC2Instance.region, and
EBSVolume.region.
- EFFECTIVE_SLA - Filter by effective SLA Domain.
- NAME_OR_EMAIL_ADDRESS - Filter by name or email-address of O365 user.
- CLUSTER_ID - Filter Rubrik CDM objects by cluster ID.
- IS_GHOST - Filter archived and non-relic managed-objects.
- AZURE_REGION - Filter by AzureSubscription.region_spec.region, AzureResourceGroup.region,
AzureVm.Region and AzureDisk.region.
- EC2_INSTANCE_TYPE - Filter by Ec2Instance.type.
- EBS_VOLUME_TYPE - Filter by EbsVolume.type.
- AWS_VPC_ID - Filter by VPC ID.
- AWS_NATIVE_ACCOUNT_ID - Filter by AWS account ID.
- EC2_INSTANCE_NAME_OR_INSTANCE_ID - Filter by EC2 instance name or instance ID.
- EBS_VOLUME_NAME_OR_VOLUME_ID - Filter by EBS volume name or volume ID.
- IS_REPLICATED - Filters replicated workloads.
- IS_PROTECTED - Filter by whether object is protected by an SLA Domain.
- AWS_TAG - Filter by aws_native_tags.
- ON_OR_ABOVE_CLUSTER_VERSION - Filter by software version of the cluster.
- AZURE_VM_SUBSCRIPTION_ID - Filter Azure virtual machines on subscription ID.
- AZURE_VNET_NAME - Filter Azure virtual machines on VNet name.
- AZURE_VM_SIZE - Filter Azure virtual machines on virtual machine size.
- AWS_NATIVE_EC2_INSTANCE_ID - ID of the AWS native EC2 instance (Rubrik ID), applicable for filtering
EBS volumes with their EC2 instance IDs. Applicable only if the object
type is AwsNativeEbsVolume.
- OS_TYPE - Filter physical hosts by OS type.
- OS_NAME - Filter physical hosts by OS name.
- O365_SPECIFIC_TYPE - O365 specific type: O365_SHARED_USER, O365_SHARED_MAILBOX...This filter is
introduced to support api-server since it is not convenient to add object-specific
subtype knowledge there. To query for shared users, we can either:
1. Specify O365_USER in object type AND this filter with value O365_SHARED_USER
(api-server way)
2. Specify O365_SHARED_USER in object type, ignore this filter
(others should do this).
- NAME_EXACT_MATCH - Filter by exact name match.
- FILESET_SLA - Filter physical hosts by SLAs attached to their filesets.
- FILESET_TEMPLATE_ID - Filter physical hosts by which fileset templates are attached
to them.
- FILESET_TEMPLATE_OS_TYPE - Filter fileset templates by OS Type.
- AZURE_DISK_SUBSCRIPTION_ID - Filter Azure disks by subscription ID.
- AZURE_DISK_SIZE - Filter Azure disks on Disk size.
- AZURE_DISK_ATTACHED_VM - Filter Azure disks by ID of the attached virtual machine.
- EC2_INSTANCE_INDEXING_STATUS - Filter EC2 Instances by status of indexing. Possible values for
filter are generated strings from AwsIndexingStatusFilter enum.
- EBS_VOLUME_INDEXING_STATUS - Filter EBS Volumes by status of indexing.
- AZURE_DISK_TYPE - Filter Azure disks on Disk type.
- HAS_PARENT_SNAPPABLE - Filter if a workload has parent workload.
- CLUSTER_TYPE - Filter clusters by the ClusterTypeEnum.
- GCP_NATIVE_PROJECT_ID - Filter by GCP project ID.
- AWS_NATIVE_ACCOUNT_ENABLED_FEATURE - Filter AWS native accounts based on the features enabled for them.
- AWS_NATIVE_RDS_DB_ENGINE - Filter by RDS Instace DB Engine.
- AWS_NATIVE_RDS_DB_INSTANCE_CLASS - Filter by RDS Instance DB Instance Class.
- EFFECTIVE_SLA_SOURCE_OBJECT - Filter to include or exclude objects with a specific effective SLA
source object.
- GCP_NATIVE_INSTANCE_NAME_OR_NATIVE_ID - Filter by GCP instance native ID or name.
- GCP_NATIVE_PROJECT_NAME_OR_PROJECT_NUMBER - Filter by GCP project name or project number.
- GCP_NATIVE_REGION - Filter by GCP region.
- GCP_NATIVE_INSTANCE_TYPE - Filter by GCP instance type.
- GCP_NATIVE_INSTANCE_NETWORK_NAME - Filter by GCP Instance Network Name.
- AZURE_TAG - Filter by azure_native_tags.
- PHYSICAL_HOST_ID - Filter by the ID of a Physical Host.
- EFFECTIVE_SLA_TYPE - Filter by the SLA type of the effective SLA.
- SAP_HANA_SYSTEM_ID - Filter by the ID of parent SAP HANA system.
- PHYSICAL_HOST_CONNECTION_STATUS - Filter by the RBS status of the physical host.
- GCP_LABEL - Filter by gcp_native_labels.
- SAP_HANA_SYSTEM_STATUS - Filter by status of SapHanaSystem.
- GCP_NATIVE_DISK_NAME_OR_NATIVE_ID - Filter by GCP Disk name or native ID.
- GCP_NATIVE_DISK_LOCATION - Filter by GCP Disk location (for regional disk: location=region, for zonal disk: location=zone).
- GCP_NATIVE_DISK_PROJECT - Filter by GCP Disk project name.
- PHYSICAL_HOST_EFFECTIVE_SLA - Filter by the SLA Domain of the host filesets.
- SAP_HANA_SYSTEM_SID - Filter by SID of SapHanaSystem.
- GCP_NATIVE_DISK_TYPE - Filter by GCP Disk type.
Text of the GCP_DISK_TYPE can have one of the following values:
regional-pd-ssd regional-pd-standard regional-pd-balanced
zonal-pd-ssd zonal-pd-standard zonal-pd-balanced.
- DOES_PHYSICAL_HOST_HAVE_RELIC_FILESETS - Filter by relic filesets of a physical host.
- LOCATION - Filter by location or path of an object.
- AZURE_RG_SUBSCRIPTION_ID - Filter Azure resource groups by subscription ID.
- GCP_NATIVE_PROJECT_NATIVE_ID - Filter GCP projects by their native ID.
- AZURE_DISK_CRG_NAME - Filter Azure disks by common resource group name.
- AZURE_VM_CRG_NAME - Filter Azure virtual machines on common resource group name.
- AZURE_DISK_CRG_SUBSCRIPTION_ID - Filter Azure disks on subscription ID of common resource group.
- AZURE_VM_CRG_SUBSCRIPTION_ID - Filter Azure virtual machines on subscription ID of common resource group.
- KUPR_CLUSTER_STATUS - Filter Kubernetes clusters based on connection status.
- KUPR_CDM_CLUSTER_ID - Filter Kubernetes clusters based on associated Rubrik cluster.
Since the Kubernetes cluster is natively managed by Rubrik SaaS, a separate filter is used.
- KUPR_NAMESPACE_CLUSTER_STATUS - Filter Kubernetes namespace based on the connection status of the parent.
- KUPR_NAMESPACE_CDM_CLUSTER_ID - Filter Kubernetes namespaces based on the associated Rubrik cluster of the parent Kubernetes cluster.
Since Kubernetes namespace is natively managed by Rubrik SaaS, a separate filter is used.
- GUEST_OS_TYPE_FOR_FILE_RESTORE - Filter VSphere and Hyper-V virtual machines by guest OS type for file export.
- FAILOVER_CLUSTER_ID - Filter by ID of parent of Failover Cluster.
- AZURE_RG_DISK_OR_VM_SLA - Filter Azure resource groups by disk SLA or virtual machine SLA.
- IS_ACTIVE - Return only the workloads that are active.
An active workload is a workload that is without a workload group or
workload with the highest primary sequence number in the workload group.
- IS_NOT_BLUEPRINT_CHILD - Workload must not be a member of any active Blueprint.
- DOES_SHAREPOINT_HAVE_RELIC_OBJECTS - Filter whether the sharepoint is relic or contains relic object.
- FAILOVER_CLUSTER_APP_ID - Filter by the ID of Failover cluster app.
- AZURE_NATIVE_VM_EXOCOMPUTE_CONNECTED - Filters Azure virtual machines whose regions have a "CONNECTED" exocompute.
- AZURE_NATIVE_DISK_EXOCOMPUTE_CONNECTED - Filters Azure disks whose regions have a "CONNECTED" exocompute.
- AZURE_NATIVE_VM_INDEXING_STATUS - Filter by the "indexing status" of Azure VMs.
- AZURE_NATIVE_DISK_INDEXING_STATUS - Filter by the "indexing status" of Azure disks.
- REGEX - Filter by the name by a given regex expression.
- CASSANDRA_SOURCE_ID - Filter by ID of parent Cassandra Source.
- CASSANDRA_KEYSPACE_ID - Filter by ID of parent Cassandra Keyspace.
- VSPHERE_GET_ROOT_RESTORE_HIERARCHY - Filter for the the root level of compute resources for the restore
hierarchy, which includes compute clusters and standalone hosts.
- DOES_PHYSICAL_HOST_HAVE_RELIC_VOLUME_GROUP - Filter by relic volume group of a physical host.
- PHYSICAL_HOST_BY_VOLUME_GROUP_EFFECTIVE_SLA - Filter by the SLA Domain of the volume group of the physical host.
- AZURE_SQL_DB_RG_NAME - Filter Azure SQL Databases on resource group name.
- AZURE_SQL_DB_SUBSCRIPTION_ID - Filter Azure SQL Databases on subscription ID.
- AZURE_SQL_DB_SERVER_RG_NAME - Filter Azure SQL Database Servers on resource group name.
- AZURE_SQL_DB_SERVER_SUBSCRIPTION_ID - Filter Azure SQL Database Servers on subscription ID.
- AZURE_SQL_MI_DB_RG_NAME - Filter Azure SQL Managed Instance Databases on resource group name.
- AZURE_SQL_MI_DB_SUBSCRIPTION_ID - Filter Azure SQL Managed Instances Databases on subscription ID.
- AZURE_SQL_MI_SERVER_RG_NAME - Filter Azure SQL Managed Instance Database Servers on resource group name.
- AZURE_SQL_MI_SERVER_SUBSCRIPTION_ID - Filter Azure SQL Managed Instances Database Servers on subscription ID.
- AZURE_RG_WORKLOAD_TYPES_SLA_DOMAIN - Filter Azure Resource Groups by SLAs of given workload types.
SLAs need to be passed as "texts" and workload types need to be
passed as "object_type_filter_params".
Note: When using this filter for more than two types of workloads,
test the performance for large data sizes because internally the operation performs
some heavy joins to filter the results.
- HOST_OPERATING_SYSTEM - Filter the hosts by their Operating System.
- UDF_DATABASE_TYPE - Filter based on type of database in UDF schema.
- CLOUD_NATIVE_SERVER_NAME_FILTER - Filter cloud native databases using server name.
- DOES_PHYSICAL_HOST_HAVE_PROTECTED_VOLUME_GROUP - Filter physical hosts that have protected volume group.
- DB2_INSTANCE_ID - Filter based on fid of DB2 instance.
- DB2_INSTANCE_STATUS - Filter by status of Db2Instance.
- CASSANDRA_SOURCE_STATUS - Filter by status of CassandraSource.
- AZURE_NATIVE_SUBSCRIPTION_ENABLED_FEATURE - Filter Azure native subscriptions based on the features enabled for them.
- MONGODB_SOURCE_ID - Filter by ID of parent MongoDB Source.
- MONGODB_DATABASE_ID - Filter by ID of parent MongoDB Keyspace.
- MONGODB_SOURCE_STATUS - Filter by status of MongoDB Source.
- HOST_CBT_STATUS - Filter hosts based on CBT status.
- IS_HOST_PROTECTED - Filter physical hosts that have protected filesets.
- PHYSICAL_HOST_BY_CLOUD_INSTANCE_ID - Filter physical host by cloud instance id.
- CLOUD_INSTANCE_HOST_DESCENDANT_OBJECT_TYPE - Filter cloud instance physical host by descendant object type.
- DOES_NAS_VOLUME_HAVE_SMC - Filter NAS volumes based on whether they are associated
with a SnapMirror Cloud object.
- NAS_VOLUME_EFFECTIVE_SLA - Filter by the SLA Domain of the SnapMirror Cloud objects under
the NAS volume.
- NAS_NAMESPACE_ID - Filter by the ID of the NAS namespace.
- EXCHANGE_DATABASE_BY_DAG_ID - Filter Exchange Databases by the ID of the Exchange Dag.
- EXCHANGE_DATABASE_BY_SERVER_ID - Filter Exchange Databases by the ID of the Exchange Server.
- EXCHANGE_DATABASE_BY_HOST_ID - Filter Exchange Databases by the ID of the Exchange Host.
- MANAGED_VOLUME_TYPE - Filter Managed Volume Type.
- VSPHERE_DATASTORE_IS_LOCAL - Filter isLocal of virtualhost.descendant.
- IS_ACTIVE_AMONG_DUPLICATED_OBJECTS - Filters active object from a group of duplicated objects.
- RUBRIK_NATIVE_HAS_UNINDEXED_OR_EXPIRED_SNAPSHOT - Filter by whether Rubrik SaaS native workload object
has an unindexed snapshot or it has a snapshot that is expired
and has an unmerged index.
- IS_UNMANAGED_OBJECT - Filter unmanaged objects.
- NUTANIX_VM_BY_AGENT_STATUS - Filter Nutanix virtual machines by the agent's connection status.
- NUTANIX_VM_BY_NUTANIX_CLUSTER_CDMID - Filter Nutanix virtual machines by the Nutanix cluster CDMID.
- IS_MAIN_MOUNT - Filter Live Mounts from Managed Volume Exports.
- MANAGED_VOLUME_ID - Filter Managed Volume Exports for a given Managed Volume ID.
- EXCHANGE_SERVER_BY_DAG_ID - Filter Exchange Server by the ID of the Exchange Dag.
- EFFECTIVE_RETENTION_SLA - Filter managed objects by the SLA Domain ID. Objects returned are
either retained or protected by the SLA Domain.
- NAS_VENDOR_TYPE - Filter by the vendor type of the NAS System.
- ORGANIZATION_ID - Filter by organization ID.
- EXCLUDED_SHAREPOINT_LIBRARY_TYPE - Filter SharePoint Libraries by excluding list template types.
- NAS_SHARE_TYPE - Filter by the type of the NAS Share.
- NAS_SHARE_HIDDEN - Filter by hidden shares.
- NAS_SHARE_SLA - Filter by the effective SLA Domain ID of the NAS Share.
- NAS_SHARE_STALE - Filter by stale shares.
- CLOUD_INSTANCE_CDM_APP_PROTECTION_SETUP - Filter cloud instances based on whether CDM App Protection
is setup through a cloud cluster.
- AWS_INSTANCE_CC_OR_CNP_RBS_CONNECTION_STATUS - Filter AWS EC2 instances based on RBS connection status.
- AZURE_VM_CC_OR_CNP_RBS_CONNECTION_STATUS - Filter Azure Virtual Machines based on RBS connection status.
- NAS_SHARE_NAMESPACE_ID - Filter by the Namespace ID of the NAS Share.
- MANAGED_VOLUME_EXPORT_ID - Filter by Managed Volume Export ID.
- IS_NAS_SHARE_PROTECTED - Filter by the protection status of a NAS share.
- DOES_NAS_SHARE_HAVE_RELIC_FILESETS - Filter by relic filesets of a NAS Share.
- PHYSICAL_HOST_BY_MSSQL_EFFECTIVE_SLA - Filter by SLA domain of the Microsoft SQL (MSSQL) hosts.
- IS_MANAGED_VOLUME_ARCHIVED - Filter child objects by Managed Volume archival status.
- EFFECTIVE_SLA_WITH_RETENTION_SLA - The behavior of this filter is similar to the EFFECTIVE_SLA filter,
except, the behavior when it returns objects that have a
retention SLA Domain assigned along with the DoNotProtect SLA Domain.
- SAP_HANA_DATABASE_CDM_ID - Filter by the Rubrik CDM ID of the SAP HANA database.
- CDP_VM_NAME - Filter by name of CDP Virtual Machine.
- CDP_VM_EFFECTIVE_SLA_ID - Filter by effective SLA Domain name of CDP Virtual Machine.
- CDP_VM_SOURCE_CLUSTER_ID - Filter by source cluster of the CDP Virtual Machine.
- CDP_LOCAL_STATUS - Filter by CDP state of CDP Virtual Machine.
- CDP_REPLICATION_STATUS - Filter by CDP replication state of CDP Virtual Machine.
- CDP_IO_FILTER_STATUS - Filter by IO filter installation status of CDP Virtual Machine.
- CDP_VMS - Filter by CDP Virtual Machines.
- VCD_VAPP_TYPE - Filter vCD vApps by type.
- AWS_NATIVE_CLOUD_TYPE - Filter by the AWS Cloud Type.
- IS_KUPR_HOST - Filter the kooper hosts from the host list.
- M365_PREFERRED_DATA_LOCATION - Filter by preferred data location. Applicable for M365 workloads.
- IS_MOUNT - Filter MSSQL databases that are Live Mounts.
- IS_LOG_SHIPPING_SECONDARY - Filter MSSQL databases that are log shipping secondaries.
- O365_GROUP_TYPE - Filter by group type. Applicable to Microsoft 365 group workloads.
- FAILOVER_CLUSTERS_BY_MSSQL_EFFECTIVE_SLA - Filter by SLA domain of the Microsoft SQL (MSSQL) Failover Clusters.
- MONGO_SOURCE_ID - Filter by ID of parent Mongo Source.
- MONGO_DATABASE_ID - Filter by ID of parent Mongo Database.
- DB2_DB_TYPE - Filter the Db2 databases by database type.
- RECOVERY_PLAN_NAME - Filter by recovery plan name.
- RECOVERY_PLAN_TYPE - Filter by recovery plan type.
- IS_RECOVERY_PLAN_VISIBLE - Filter by recovery plan visibility.
- FAILOVER_CLUSTER_CONNECTION_STATUS - Filter by failover cluster connection status.
- FAILOVER_CLUSTER_APP_CONNECTION_STATUS - Filter by failover cluster app connection status.
- HAS_UNEXPIRED_SNAPSHOTS - Filter objects with unexpired snapshots.
- O365_ORGANIZATION_ID - Filter objects by Microsoft Office 365 organization ID.
- RECOVERY_STATUS - Filter by recovery status.
- DOES_PHYSICAL_HOST_HAVE_PROTECTED_FILESETS - Filter physical hosts that have protected filesets.
- IS_DELETED_IN_CDM - Filter workloads deleted from the Rubrik cluster.
- HOST_VENDOR_TYPE - Filter by the vendor type of the NAS Host.
- NUTANIX_PRISM_CENTRAL_ID - Filter Nutanix clusters by Nutanix Prism Central ID(s).
- MONGO_COLLECTION_PROTECTED - Filter protected MongoDB collections.
- TOP_LEVEL_SITES_OF_O365_ORG - Filter objects that are top level sites of all the O365 Orgs.
Note that an org ID is not passed as a filter here so the top level
sites under all the O365 orgs are returned.
- HOST_MIGRATION_STATUS - Filter according to the migration status of the physical hosts.
- HOST_SHARE_MIGRATION_STATUS - Filter according to the migration status of the host shares.
- FILESET_MIGRATION_STATUS - Filter according to the migration status of the filesets.
- DOMAIN_CONTROLLER_FSMO_ROLE - Filter by FSMO role of a domain controller.
- ACTIVE_DIRECTORY_DOMAIN_NAME - Filter by name of an Active Directory domain.
- NAS_SYSTEM_FOR_NAS_MIGRATION - Filter by NAS System.
- SAASAPPS_NATURAL_ID - Filter according to the natural ID field of the SaaS app resource.
- HYPERV_VM_BY_AGENT_STATUS - Filter Hyper-V virtual machines by the agent's connection status.
- JIRA_PROJECT_TYPE - Filter by the Jira project type.
- JIRA_PROJECT_KEY_OR_NAME - Filter by the Jira project key or name.
- JIRA_PROJECT_LEAD - Filter by the Jira project lead.
- NUTANIX_SHOW_ONLY_STANDALONE_CLUSTERS - Filter out the standalone Nutanix cluster objects that are not
associated with any Prism Central object.
- DOMAIN_CONTROLLER_CONNECTION_STATUS - Filter by the Active Directory domain controller connection status.
- MIGRATED_HOSTS_WITH_GHOST_OBJECTS - Filter to show all migrated hosts, including ghost objects.
- MSSQL_IS_HOST_PROTECTED - Filter Microsoft SQL Server hosts that are protected by an SLA Domain.
- MSSQL_IS_FAILOVER_CLUSTER_PROTECTED - Filter Microsoft SQL Server failover clusters that are protected by an SLA Domain.
- HAS_EXPIRED_INDEXED_SNAPSHOTS - Filter objects if they have snapshots that are expired and indexed.
- MANAGED_VOLUME_EXPORT_MOUNT_TYPE - Filter according to the Managed Volume export mount type.
- MIGRATED_HOST_SHARES_WITH_GHOST_OBJECTS - Filter to show all migrated host shares, including ghost objects.
- RUBRIK_NATIVE_HAS_AT_LEAST_ONE_SNAPSHOT - Filter by objects with at least one snapshot.
- K8S_CLUSTER_NAME - Filter based on Kubernetes cluster name.
- HOST_DOMAIN_CONTROLLER_FID - Filter hosts based on the domain controller FID.
- EXCLUDED_ROOT_RESOURCE_POOL_TYPE - Filter to exclude root resource pool.
- VMWARE_VM_TEMPLATE_TYPE - Filter template type of VMware virtual machines.
- K8S_CLUSTER_STATUS - Filter by the status of the K8s cluster.
- MANAGED_VOLUME_HOST_ID - Filter the Managed Volume based on its host ID.
- MANAGED_VOLUME_HOST_CONNECTION_STATUS - Filter the Managed Volume based on the RBS status of its host.
- DEDUPE_NUTANIX_PRISM_CENTRAL_OBJECTS - Filter to select a singular object from a group of duplicated nutanix objects.
- NUTANIX_VM_BY_CAT_VAL_ID - Filter Nutanix virtual machines by Nutanix Category Value ID(s).
- HYPERV_HOST_OR_SERVER_NAME - Filter Hyperv servers by Windows Host name or Hyperv Server name.
- AZURE_BLOB_STORAGE_ACCOUNT_RG_NAME - Filter Azure storage accounts by resource group name.
- AZURE_BLOB_STORAGE_ACCOUNT_SUBSCRIPTION_ID - Filter Azure storage accounts by subscription ID.
- AZURE_BLOB_STORAGE_ACCOUNT_ACCESS_TIER - Filter Azure storage accounts by access tier.
- AZURE_BLOB_STORAGE_ACCOUNT_HNS_STATUS - Filter Azure storage accounts by hierarchical namespace status.
- ACTIVE_DIRECTORY_DOMAIN_SID - Filter by the SID of the Active Directory domain.
- VMWARE_VCD_HOSTNAME - Filter by vCD hostname.
- GCP_REGION - Filter by the regions for GCP workloads.
- ANCESTOR_ID - Filter the managed objects based on the ancestor IDs.
- SALESFORCE_OBJECT_TYPE - Filter by Salesforce object type.
- SALESFORCE_NAME_OR_LABEL - Filter by Salesforce name or label.
- DOMAIN_CONTROLLER_DOMAIN_SID - Filter domain controller by domain SID.
- SAASAPPS_IS_RECOVERY_TARGET_ONLY - Filter SaaS Apps organizations based on whether they only support
recovery.
- O365_SITE_NAME_OR_URL - Filter by the name or URL of the SharePoint site in Microsoft 365.
- POSTGRES_DB_CLUSTER_ID - Filter the Postgres Databases based on its Database Cluster
Id.
- POSTGRES_DB_CLUSTER_HOST_CONNECTION_STATUS - Filter the Postgres Database Cluster based on its host
connection status.
- ORACLE_OS_TYPE - Filter Oracle host and RAC objects by OS type.
- RECOVERY_PLAN_WORKLOAD_TYPE - Filter by Recovery Plan workload type.
- VMWARE_VM_MOID - Filter by moid of VMware virtual machines.
- HAS_EXPIRED_NON_GCED_SNAPSHOTS - Filter objects with snapshots that have expired but
not been garbage-collected.
- VMWARE_IS_STANDALONE_HOST - Filter VMware standalone hosts from vCenters and standalone hosts.
- SENSITIVITY_STATUS - Filter by sensitivity status.
- HAS_EXPIRED_NON_GCED_SNAPSHOT_COUNT_UNSET - Filter objects for which the expired_non_gced_snapshot_count field
is not set.
- SAASAPPS_ORGANIZATION_SCOPE - Filter the SaaS Apps organizations by their scopes.
- IS_UNACCESSED - Filter objects that have not been accessed for over 90 days.
- PHYSICAL_HOST_EXCLUDE_IDS - Filter physical host objects by excluding hosts from the output that
that have IDs specified by the caller.
- PROTECTION_STATUS - Filter by the protection status of the object.
- MONGO_MANAGEMENT_TYPE - Filter the MongoDB source by the management type.
NATIVE for Native management type and OPSMANAGER for OpsManager management type.
- RECOVERY_PLAN_SOURCE_LOCATION - Filter by recovery plan source location.
- RECOVERY_PLAN_TARGET_LOCATION - Filter by recovery plan target location.
- DOMAIN_HAS_FOREST - Filter domains by forest.
- M365_BACKUP_STORAGE_PROTECTION_STATUS_MISMATCH - Filter objects with mismatched SLA Domain and backup storage protection
status.
- AWS_NATIVE_FEATURE_CONNECTED_STATUS - Filter those objects for which the given AWS feature status is
connected.
- HYPERV_VM_MAC_ADDRESS - Filter Hyper-V virtual machine using a MAC Address.
+mo:filter:db:table=cdm_hyperv_virtual_machine
+mo:filter:db:column=mac_addresses
- VMWARE_VM_MAC_ADDRESS - Filter VMWare virtual machine using a MAC Address.
+mo:filter:db:table=cdm_vmware_virtual_machine
+mo:filter:db:column=resource_spec
- HOST_BY_AGENT_ID - Filter Host by Agent ID.
+mo:filter:db:table=cdm_host
+mo:filter:db:column=agent_id
+mo:filter:db:index:key=agent_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- INCLUDE_INDEPENDENT_REPLICA - Filter independent replica objects on which you can assign
an SLA Domain independently, without depending on source objects.
- MSSQL_IS_FAILOVER_CLUSTER_UNPROTECTABLE - Filter Microsoft SQL Server failover clusters that are unprotectable.
+mo:filter:db:table=cdm_windows_cluster
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- NAS_SHARE_SYSTEM_NAME - Filter according to the system name of the NAS Share.
- NAS_NAMESPACE_SYSTEM_NAME - Filter according to the system name of the NAS Namespace.
- ACTIVE_DIRECTORY_FOREST_BY_ROOT_DOMAIN_SID - Filter by the SID of Active Directory Forest.
+mo:filter:db:table=cdm_active_directory_forest
+mo:filter:db:column=forest_root_domain_sid
+mo:filter:db:index:key=forest_root_domain_sid_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- CLOUDDIRECT_NAS_SHARE_PROTOCOL - Filter by the protocol of the NAS Cloud Direct workload.
- CLOUDDIRECT_NAS_SHARE_HIDDEN - Filter by hidden objects.
- CLOUDDIRECT_NAS_VENDOR_TYPE - Filter by the vendor type of the NAS Cloud Direct system.
- CLOUDDIRECT_NAS_NAMESPACE_NAME - Filter by the name of the NAS Cloud Direct namespace.
- CLOUDDIRECT_NAS_SHARE_NAMESPACE_NAME - Filter by the name of the NAS Cloud Direct share namespace.
- CLOUDDIRECT_NAS_SHARE_VENDOR_TYPE - Filter by the system vendor type of the NAS Cloud Direct object.
- CLOUDDIRECT_NAS_NAMESPACE_VENDOR_TYPE - Filter by the system vendor type of the NAS Cloud Direct namespace.
- CLOUDDIRECT_NAS_SYSTEM_NAME - Filter by the name of the NAS Cloud Direct system.
- CLOUDDIRECT_NAS_SHARE_SYSTEM_NAME - Filter by the system name of the NAS Cloud Direct share.
- CLOUDDIRECT_NAS_NAMESPACE_SYSTEM_NAME - Filter by the system name of the NAS Cloud Direct namespace.
- VMWARE_SNAPSHOT_CONSISTENCY - Filter VMware objects according to the snapshot consistency mandate.
- MYSQLDB_INSTANCE_ID - Filter the MySQL Databases based on its Instance Id.
- MYSQLDB_HOST_CONNECTION_STATUS - Filter the MySQL Instance based on its host.
connection status.
- K8S_NAMESPACE_ID - Filter according to the Kubernetes namespace IDs.
+mo:filter:db:table=cdm_k8s_virtual_machine
+mo:filter:db:column=k8s_namespace_id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:table=cdm_k8s_namespace_v2
+mo:filter:db:column=fid
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
- NAS_NAMESPACE_VENDOR_TYPE - Filter according to the NAS namespace vendor.
- NAS_SHARE_VENDOR_TYPE - Filter according to the NAS share vendor.
- D365_TABLE_TYPE - Filter by the D365 dataverse table type.
- K8S_CLUSTER_ID - Filter based on the Kubernetes cluster IDs.
+mo:filter:db:table=cdm_k8s_virtual_machine
+mo:filter:db:column=k8s_cluster_uuid
+mo:filter:db:column=cluster_uuid
+mo:filter:db:table=cdm_k8s_cluster
+mo:filter:db:column=fid
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
+mo:sort:db:index:key=k8s_cluster_uuid_cluster_uuid
+mo:sort:db:index:seq=4
+mo:sort:db:index:type=BTREE
+mo:sort:db:index:unique=true
- CLOUDDIRECT_NAS_SHARE_PARENT_ID - Filter according to the NAS Cloud Direct share parent ID.
- CLOUDDIRECT_NAS_SHARE_ID - Filter according to the NAS Cloud Direct share ID.
- RECOVERY_PLAN_AZURE_SOURCE_SUBSCRIPTION - Filter by recovery plan azure source subscription.
- RECOVERY_PLAN_AZURE_TARGET_SUBSCRIPTION - Filter by recovery plan azure target subscription.
- RECOVERY_PLAN_AZURE_REGION - Filter by recovery plan azure region.
- K8S_CLUSTER_ID_ON_NAMESPACE - Filter according to the ID of the Kubernetes cluster on the Kubernetes namespace.
+mo:filter:db:table=cdm_k8s_namespace_v2
+mo:filter:db:column=k8s_cluster_uuid
+mo:filter:db:column=cluster_uuid
+mo:filter:db:table=cdm_k8s_cluster
+mo:filter:db:column=fid
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
- CLOUD_DIRECT_NAS_SHARE_POLICY_NAME - Filter by the name of the policy assigned to the NAS Cloud Direct share.
+mo:filter:db:table=clouddirect_nas_share
+mo:filter:db:column=nas_share_parameters
- CLOUD_DIRECT_NAS_SHARE_STALE - Filter the result according to the stale NAS Cloud Direct shares.
+mo:filter:db:table=clouddirect_nas_share
+mo:filter:db:column=is_stale
+mo:filter:db:column=fid
+mo:filter:db:index:key=stale_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- RECOVERY_PLAN_STATUS - Filter by recovery plan status.
- MSSQL_HOST_CONNECTION_STATUS - Filter by the RBS status of the MSSQL host.
+mo:filter:db:table=rsc_mssql_host
+mo:filter:db:column=host_fid
+mo:filter:db:index:key=host_fid_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=last_status
+mo:filter:db:index:key=NULL // no matching index for last_status (json column)
+comment: This is a re-implementation of the PHYSICAL_HOST_CONNECTION_STATUS
+comment: filter for the Host -> MSSQL host hierarchy migration, so the lack of
+comment: matching index is inherited. That said, there have not been customer
+comment: complaints regarding the original filter, so it seems performance
+comment: is acceptable. The number of MSSQL hosts is expected to be <100k.
- MSSQL_HOST_BY_MSSQL_EFFECTIVE_SLA - Filter by the SLA Domain of the Microsoft SQL (MSSQL) hosts.
+mo:filter:db:table=rsc_mssql_host
+mo:filter:db:column=host_fid
+mo:filter:db:index:key=host_fid_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=managed_object_with_snappable_type
+mo:filter:db:column=id
+mo:filter:db:column=effective_sla_id
+mo:filter:db:column=effective_sla_type
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_mssql_instance
+mo:filter:db:column=fid
+mo:filter:db:column=cluster_uuid
+mo:filter:db:column=host_id
+mo:filter:db:column=is_archived
+mo:filter:db:index:key=NULL // no matching index for is_archived.
+comment: This is a re-implementation of the PHYSICAL_HOST_BY_MSSQL_EFFECTIVE_SLA
+comment: filter for the Host -> MSSQL host hierarchy migration, so the lack of
+comment: matching index is inherited. That said, there have not been customer
+comment: complaints regarding the original filter, so it seems performance
+comment: is acceptable. The number of MSSQL hosts is expected to be <100k.
- MSSQL_HOST_CBT_STATUS - Filter MSSQL hosts by CBT status.
+mo:filter:db:table=rsc_mssql_host
+mo:filter:db:column=host_fid
+mo:filter:db:index:key=host_fid_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_configuration_entry
+mo:filter:db:column=cluster_uuid
+mo:filter:db:column=namespace
+mo:filter:db:column=name
+mo:filter:db:column=value
+mo:filter:db:index:key=cdm_entry_idx_namespace_name_cluster_uuid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+comment: This is a re-implementation of PHYSICAL_HOST_CBT_STATUS
+comment: filter for the Host -> MSSQL host hierarchy migration.
- IS_SAP_HANA_SYSTEMDB - Filter SYSTEMDB SAP HANA databases.
+mo:filter:db:table=cdm_sap_hana_database
+mo:filter:db:column=name
- GCP_NATIVE_DISK_INDEXING_STATUS - Filter by the "indexing status" of GCP disks.
- GCP_NATIVE_VM_INDEXING_STATUS - Filter by the "indexing status" of GCP VMs.
- AWS_NATIVE_IS_ELIGIBLE_FOR_EC2_PROTECTION - Filter EC2 workloads by their eligibility for protection.
Eligibility is determined by whether the AWS native account is not
archived and has the protection feature enabled for EC2.
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=feature_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AWS_NATIVE_IS_ELIGIBLE_FOR_RDS_PROTECTION - Filter RDS workloads by their eligibility for protection.
Eligibility is determined by whether the AWS native account is not
archived and has the protection feature enabled for RDS.
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=feature_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AWS_NATIVE_IS_ELIGIBLE_FOR_S3_PROTECTION - Filter S3 workloads by their eligibility for protection.
Eligibility is determined by whether the AWS native account is not
archived and has the protection feature enabled for S3.
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=feature_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- PHYSICAL_HOST_RBS_UPGRADE_STATUS - Filter by the RBS upgrade of the physical host.
+mo:filter:db:table=cdm_host
+mo:filter:db:column=rba_package_upgrade_info
- DB2_HOST_ID - Filter the Db2 databases based on the host FID.
+mo:filter:db:table=cdm_udf_db
+mo:filter:db:column=database_id
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:table=cdm_udf_db_instance
+mo:filter:db:column=database_ids
+mo:filter:db:column=host_ids
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- INCLUDE_DIRECT_ASSIGN_OBJECT - Filter will retrieve all objects with SLA Domains assigned directly.
- VMWARE_DATASTORE_DEVICE_NAME - Filter VMware datastore connections by their device names.
+mo:filter:db:table=cdm_vmware_datastore
+mo:filter:db:column=vmfs_volume
- VMWARE_DATASTORE_ID - Filter VMware virtual machines by their datastore IDs.
+mo:filter:db:table=cdm_vmware_datastore
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- RSC_TAG_ID - Filter by RSC tag ID.
- DB2_CDM_DATABASE_ID - Filter the Db2 databases using the database ID generated
by CDM (database_id column).
+mo:filter:db:table=cdm_udf_db
+mo:filter:db:column=database_id
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- IS_DOMAIN_CONTROLLER - Filter hosts that are domain controllers.
- LINUX_OS_TYPE - Filter objects based on the Linux operating system type.
+mo:filter:db:table=cdm_host
+mo:filter:db:column=operating_system
+mo:filter:db:index:key=operating_system
- DATA_TYPES - Filter objects by data types (analyzers) for data classification.
+mo:filter:db:table=data_gov_predefined_analyzer
+mo:filter:db:column=analyzer_uuid
+mo:filter:db:index:key=analyzer_uuid_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- RECOVERY_PLAN_AWS_SOURCE_ACCOUNT - Filter the recovery plan by the AWS source account.
- RECOVERY_PLAN_AWS_TARGET_ACCOUNT - Filter the recovery plan by the AWS target account.
- RECOVERY_PLAN_AWS_REGION - Filter the recovery plan by the AWS region.
- K8S_PS_CREATION_TYPE - Filter ProtectionSet objects based on the creation type.
+mo:filter:db:table=cdm_k8s_protection_set
+mo:filter:db:column=creation_type
- K8S_PS_SCOPE_TYPE - Filter ProtectionSet objects based on the scope type.
+mo:filter:db:table=cdm_k8s_protection_set
+mo:filter:db:column=type
- IS_MICROSOFT_TEAMS_SITE - Filter Teams' sites in o365 sharepoint sites by presence of team_id.
- AWS_NATIVE_REGION_NON_EMPTY - Filter AWS native regions that have at least one workload.
A region is considered non-empty if any of its workload counters,
such as ec2_instance_count, ebs_volume_count, rds_instance_count,
s3_bucket_count, dynamo_db_table_count, glue_iceberg_catalog_count,
glue_iceberg_database_count, glue_iceberg_table_count,
s3_tables_iceberg_catalog_count, s3_tables_iceberg_namespace_count, or
s3_tables_iceberg_table_count, are greater than zero.
+mo:filter:db:table=aws_native_hierarchy_region
+mo:filter:db:column=region_id
+mo:filter:db:column=ec2_instance_count
+mo:filter:db:column=ebs_volume_count
+mo:filter:db:column=rds_instance_count
+mo:filter:db:column=s3_bucket_count
+mo:filter:db:column=dynamo_db_table_count
+mo:filter:db:column=glue_iceberg_catalog_count
+mo:filter:db:column=glue_iceberg_database_count
+mo:filter:db:column=glue_iceberg_table_count
+mo:filter:db:column=s3_tables_iceberg_catalog_count
+mo:filter:db:column=s3_tables_iceberg_namespace_count
+mo:filter:db:column=s3_tables_iceberg_table_count
+mo:filter:db:index:key=region_id
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_REGION_NON_EMPTY - Filter Azure native regions that have at least one workload.
A region is considered non-empty if any of its workload counters,
such as vms_count, disks_count, azure_sql_database_db_count,
azure_sql_managed_instance_db_count or storage_account_count
are greater than zero.
+mo:filter:db:table=azure_native_regions
+mo:filter:db:column=region_id
+mo:filter:db:column=vms_count
+mo:filter:db:column=disks_count
+mo:filter:db:column=azure_sql_database_db_count
+mo:filter:db:column=azure_sql_managed_instance_db_count
+mo:filter:db:column=storage_account_count
+mo:filter:db:index:key=region_id
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_VM_PROTECTION - Filter Virtual Machine workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for Virtual Machine.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_MANAGED_DISK_PROTECTION - Filter Managed Disk workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for Managed Disk.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_BLOB_PROTECTION - Filter Blob storage workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for Blob.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_SQL_DATABASE_DB_PROTECTION - Filter SQL Database DB workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for SQL Database DB.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_SQL_DATABASE_SERVER_PROTECTION - Filter SQL Database server workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for SQL Database
server.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_SQL_MI_DB_PROTECTION - Filter SQL MI DB workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for SQL MI DB.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_NATIVE_IS_ELIGIBLE_FOR_SQL_MI_SERVER_PROTECTION - Filter SQL MI server workloads by their eligibility for protection.
Eligibility is determined by whether the Azure native subscription is
not archived and has the protection feature enabled for SQL MI server.
+mo:filter:db:table=azure_native_subscriptions
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=azure_customer_features
+mo:filter:db:column=azure_customer_subscription_id
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=subscription_feature_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- DOMAIN_CONTROLLER_BY_GUID - Filters Active Directory domain controllers by their GUID.
+mo:filter:db:table=cdm_active_directory_domain_controller
+mo:filter:db:column=domain_controller_guid
+mo:filter:db:index:key=domain_controller_guid_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GOOGLE_WORKSPACE_USER_NAME_OR_EMAIL_ADDRESS - Filter Google Workspace users by name or primary email address.
+mo:filter:db:table=saasapps_google_workspace_users
+mo:filter:db:column=name
+mo:filter:db:column=primary_email
+mo:filter:db:index:key=natural_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GOOGLE_WORKSPACE_ORG_UNIT - Filter Google Workspace users by organization unit ID.
+mo:filter:db:table=saasapps_google_workspace_users
+mo:filter:db:column=org_unit_id
+mo:filter:db:index:key=users_to_org_unit_fk
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- K8S_CLUSTER_ID_ON_LABEL - Filter according to the ID of the Kubernetes cluster on the Kubernetes labels.
+mo:filter:db:table=cdm_k8s_labels
+mo:filter:db:column=k8s_cluster_uuid
+mo:filter:db:column=cluster_uuid
+mo:filter:db:table=cdm_k8s_cluster
+mo:filter:db:column=fid
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
- DEVOPS_NATIVE_ID - Filter by the native ID field of the DevOps object.
+mo:filter:db:table=(devops specific table based on the object type)
+mo:filter:db:column=native_id
+mo:filter:db:index:key=native_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GOOGLE_WORKSPACE_SHARED_DRIVE_ORG_UNIT - Filter Google Workspace shared drives by organization unit ID.
+mo:filter:db:table=saasapps_google_workspace_shared_drives
+mo:filter:db:column=org_unit_id
+mo:filter:db:index:key=shared_drive_to_org_unit_fk
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AWS_NATIVE_IS_ELIGIBLE_FOR_EBS_PROTECTION - Filter EBS workloads by their eligibility for protection.
Eligibility is determined by whether the AWS native account is not
archived and has the protection feature enabled for EBS.
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=feature_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AWS_NATIVE_IS_ELIGIBLE_FOR_DYNAMODB_PROTECTION - Filter DynamoDB workloads by their eligibility for protection.
Eligibility is determined by whether the AWS native account is not
archived and has the protection feature enabled for DynamoDB.
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=feature_id
+mo:filter:db:index:key=feature_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GOOGLE_WORKSPACE_USER_DRIVE_ORG_UNIT - Filter Google Workspace user drives by organization unit ID.
+mo:filter:db:table=saasapps_google_workspace_user_drives
+mo:filter:db:column=user_id
+mo:filter:db:index:key=user_drives_to_user_fk
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- INFORMIX_HOST_CONNECTION_STATUS - Filters Informix instances by their host connection status.
+mo:filter:db:table=cdm_informix_instance
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- VMWARE_HOST_SSH_ENABLED - Filter VMware ESXi hosts by SSH enabled status.
+mo:filter:db:table=cdm_vmware_host
+mo:filter:db:column=ssh_enabled
+mo:filter:db:index:key=ssh_enabled_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- VMWARE_VM_RBS_AGENT_STATUS - Filter VMware virtual machines by RBS agent status.
+mo:filter:db:table=cdm_vmware_virtual_machine
+mo:filter:db:column=agent_status
- GOOGLE_WORKSPACE_USER_MAILBOX_ORG_UNIT - Filter Google Workspace user mailboxes by organization unit ID.
+mo:filter:db:table=saasapps_google_workspace_user_mailboxes
+mo:filter:db:column=user_id
+mo:filter:db:index:key=user_mailbox_to_user_fk
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- EXCHANGE_SERVER_BY_HOST_NAME - Filter Exchange Servers by the host name.
+mo:filter:db:table=rsc_exchange_host
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=name
+mo:filter:db:index:key=name_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- EXCLUDE_RUBRIK_DATASTORE - Filter to exclude internal Rubrik-created datastores.
Excludes datastores with type NFS and name matching regex
^rubrik_[a-f0-9]{32}$.
+mo:filter:db:table=cdm_vmware_datastore
+mo:filter:db:column=name
+mo:filter:db:column=type
- WORKLOADS - Filter workloads by object name or host details.
+mo:filter:db:table=cdm_udf_db_instance
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=host_ids
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:column=name
+mo:filter:db:column=ipv4_addresses
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=sort_by_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- MANAGED_VOLUME_HAS_LAST_RESET_REASON - Filter Managed Volumes by whether they have a last reset reason.
+mo:filter:db:table=cdm_managed_volume
+mo:filter:db:column=last_reset_reason
+mo:filter:db:index:key=last_reset_reason_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- NUTANIX_VM_BY_LOCATION_STATUS - Filter Nutanix virtual machines by the location status (connection status) of their parent Nutanix cluster.
This filter allows filtering VMs based on whether their cluster is connected or disconnected.
+mo:filter:db:table=cdm_nutanix_virtual_machine
+mo:filter:db:column=fid
+mo:filter:db:column=nutanix_cluster_id
+mo:filter:db:table=cdm_nutanix_cluster
+mo:filter:db:column=id
+mo:filter:db:column=last_refresh_time
- NUTANIX_CLUSTER_AND_PC_BY_CONNECTION_STATUS - Filter both Nutanix clusters and Prism Central objects by their connection status.
This filter works on queries that return mixed NutanixCluster and NutanixPrismCentral objects.
Supports values: "CONNECTED", "DISCONNECTED".
+mo:filter:db:table=cdm_nutanix_cluster
+mo:filter:db:column=fid
+mo:filter:db:column=last_refresh_time
+mo:filter:db:table=cdm_nutanix_prism_central
+mo:filter:db:column=fid
+mo:filter:db:column=last_refresh_time
- GCP_CLOUD_SQL_ENGINE_TYPE - Filter GCP Cloud SQL instances by database engine type (MYSQL, POSTGRES, SQLSERVER).
+Implementation: Joins cloud_native_object_properties with
+property_key='engine_type'
+and filters by property_value
+mo:filter:db:table=cloud_native_object_properties
+mo:filter:db:column=property_value
+mo:filter:db:index:key=idx_property_key
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+Note: The index is on property_key (not property_value) because:
+1. property_value is a BLOB column which cannot be fully indexed
+(only prefix indexes)
+2. Low cardinality: only 3-4 possible engine types
+(MYSQL, POSTGRES, SQLSERVER)
+3. Filtering by property_key='engine_type' is highly selective
+for CloudSQL instances
+4. In-memory filtering on the small result set
+(<1000 instances typically) is efficient
- GCP_CLOUD_SQL_INSTANCE_NAME_OR_NATIVE_ID - Filter GCP Cloud SQL instances by native ID or native name.
+comment: This filter searches both the native_uri and native_name fields
+comment: in the cloud_native_resource table.
+comment: Implementation: Joins cloud_native_resource table and filters by
+comment: native_uri LIKE or native_name LIKE
+comment: Note: This filter is specific to GCP Cloud SQL instances and should
+comment: be used instead of the generic NAME filter for CloudSQL to ensure
+comment: consistent behavior across multi-object-type queries and Global Search.
+mo:filter:db:table=cloud_native_resource
+mo:filter:db:column=native_uri,native_name
+mo:filter:db:index:key=native_uri_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- NUTANIX_BY_SLA_ASSIGNMENT_TYPE - Filter Nutanix objects by SLA assignment type.
Supports values: Direct, Derived, Unassigned.
This is a multi-select filter.
+mo:filter:db:table=managed_object_with_snappable_type
+mo:filter:db:column=id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=effective_sla_source_object_id
+mo:filter:db:index:key=NULL
+comment: No dedicated index exists for effective_sla_source_object_id.
+comment: The join on id uses the PRIMARY key, and the filter on
+comment: effective_sla_source_object_id operates on the joined result set.
+comment: Performance is acceptable as Nutanix object counts are typically <100k.
- IS_DIRECTLY_PAUSED - Filter objects where direct object level pause was applied.
+mo:filter:db:table=blackout_window
+mo:filter:db:column=object_id (join)
+mo:filter:db:index:key=object_id_idx
+mo:filter:db:column=end_date (filter)
+mo:filter:db:index:key=NULL
- RECOVERY_PLAN_ROOT_DOMAIN_SID - Filter recovery plans by forest root domain SID.
Given a forest root domain SID, this filter finds the forest from
cdm_active_directory_forest table, then finds domains belonging to
that forest, then finds the corresponding domain controller IDs
from cdm_active_directory_domain_controller, and returns recovery
plans that contain those domain controllers.
+mo:filter:db:table=appflows_blueprint_child
+mo:filter:db:column=blueprint_id
+mo:filter:db:column=snappable_id
+mo:filter:db:index:key=blueprint_id
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:table=cdm_active_directory_domain_controller
+mo:filter:db:column=fid
+mo:filter:db:column=domain_id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_active_directory_domain
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:column=forest_id
+mo:filter:db:table=cdm_active_directory_forest
+mo:filter:db:column=id
+mo:filter:db:column=cluster_uuid
+mo:filter:db:column=forest_root_domain_sid
+mo:filter:db:index:key=forest_root_domain_sid_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- LIST_APPLICATION_FILTER - Filter for listing cloud native applications.
Encodes filters specific to the cloud_native_application table.
texts format: "cloud_type:<VALUE>" or "protection_status:<VALUE>".
Multiple entries of the same key are OR-combined; different keys are
AND-combined.
+mo:filter:db:table=cloud_native_application
+mo:filter:db:column=managed_object_id
+mo:filter:db:index:key=idx_cna_id
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=cloud_type
+mo:filter:db:index:key=NULL
+mo:filter:db:column=protection_status
+mo:filter:db:index:key=idx_cnar_protection
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- CLOUD_NATIVE_APPLICATION_MO_ID - Filter application workload resources by cloud native application ID.
+Implementation: Joins managed_object to
+cloud_native_application_resource (resource_id = MO ID)
+and filters on application_id.
+mo:filter:db:table=cloud_native_application_resource
+mo:filter:db:column=application_id
+mo:filter:db:column=resource_id
+mo:filter:db:index:key=uq_app_resource_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- SALESFORCE_OBJECT_BACKUP_TYPE - Filter by Salesforce object backup type (RECOMMENDED or NOT_RECOMMENDED).
This filter computes the backup type dynamically by pattern matching on
the object name.
+mo:filter:db:table=saasapps_salesforce_objects
+mo:filter:db:column=name
+mo:filter:db:index:key=NULL // no index on name column
- SAASAPPS_RTP_ENABLED - Filter SaaS workloads by whether real-time protection (RTP) is enabled
for them. Texts[0] is a boolean: "true" keeps only workloads with an
enabled RTP policy, "false" applies no filtering. The filter is ignored
unless the LIC_ENABLE_SALESFORCE_REAL_TIME_PROTECTION feature flag is
enabled for the account.
The policy is joined on workload ID through the leading column of the
index; is_enabled is a residual predicate on the matched row.
+mo:filter:db:table=saasapps_rtp_policy
+mo:filter:db:column=snappable_id
+mo:filter:db:index:key=snappable_id_org_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- VMWARE_VM_IS_VM_SERVICE_VM - Filter VMware virtual machines by whether a vSphere Supervisor runs
them through its virtual machine service.
+mo:filter:db:table=cdm_vmware_virtual_machine
+mo:filter:db:column=fid (join)
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:column=is_vm_service_vm (filter)
+mo:filter:db:index:key=NULL
+comment: No index covers is_vm_service_vm. The join on fid uses the
+comment: PRIMARY key and the flag is checked on the joined row. The UI
+comment: runs it unscoped on the vSphere VM list, as it does
+comment: VMWARE_VM_TEMPLATE_TYPE, which is also unindexed.
- GCP_NATIVE_PROJECT_ENABLED_FEATURE - Filter GCP native projects based on the features enabled for them.
+mo:filter:db:table=gcp_customer_features
+mo:filter:db:column=gcp_native_protection_feature_names
+mo:filter:db:index:key=gcp_native_project_enabled_feature_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GCP_ALLOY_DB_CLUSTER_NAME_OR_NATIVE_ID - Filter GCP AlloyDB clusters by native ID or name.
+mo:filter:db:table=cloud_native_resource
+mo:filter:db:column=native_uri,native_name
+mo:filter:db:index:key=native_uri_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- NAME_PREFIX - Filter objects whose name starts with the specified prefix.
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=updated_global_search_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- IS_RBA_ROLE_SECONDARY - Filter objects by RBA role secondary status.
+mo:filter:db:table=cdm_snappable
+mo:filter:db:column=fid
+mo:filter:db:column=rba_role
+mo:filter:db:index:key=NULL // no index on rba_role
- MYSQLDB_DATABASE_CDM_ID - Filter MySQL Databases by their CDM internal ID. Joins on
cdm_mysqldb_database.fid = managed_object.id, then filters
on cdm_mysqldb_database.id (the CDM-assigned identifier).
+mo:filter:db:table=cdm_mysqldb_database
+mo:filter:db:column=id
+mo:filter:db:index:key=id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- DEVOPS_ARCHIVAL_LOCATION_ID - Filter DevOps organizations by their archival
location ID, stored in devops_organizations
and share the backup_location_id column.
+mo:filter:db:table=devops_organizations
+mo:filter:db:column=backup_location_id
+comment: No dedicated index on backup_location_id.
+comment: devops_organizations is a per-customer-account table with
+comment: very low cardinality.
+comment: An index can be added if table size grows significantly.
- DEVOPS_EXOCOMPUTE_CLOUD_ACCOUNT_ID - Filter DevOps organizations by their exocompute
cloud account ID, stored in devops_organizations.
+mo:filter:db:table=devops_organizations
+mo:filter:db:column=exocompute_cloud_account_id
+comment: No dedicated index on exocompute_cloud_account_id.
+comment: devops_organizations is a per-customer-account table with
+comment: very low cardinality.
+comment: An index can be added if table size grows significantly.
- OBJECT_ID - Filter managed objects by their ID (FID).
+mo:filter:db:table=managed_object
+mo:filter:db:column=id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- GCP_BIG_QUERY_DATASET_NAME_OR_NATIVE_ID - Filter GCP BigQuery datasets by native ID or name.
+mo:filter:db:table=cloud_native_resource
+mo:filter:db:column=native_uri,native_name
+mo:filter:db:index:key=native_uri_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- CLOUD_NATIVE_APPLICATION_DISCOVERY_METHOD - Filter cloud native application resources by discovery method
(TAG_BASED or AUTO_DISCOVERY).
+mo:filter:db:table=cloud_native_application_resource
+mo:filter:db:column=discovery_method
+mo:filter:db:index:key=NULL
- AWS_NATIVE_ACCOUNT_SERVICE_TYPE - Filter AWS native accounts and their child objects (EC2, EBS, RDS, S3,
DynamoDB) by BaaS or non-BaaS service type.
Use texts param with values "BAAS" or "NON_BAAS".
+mo:filter:db:table=aws_native_accounts
+mo:filter:db:column=account_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=service_type
+mo:filter:db:index:key=NULL
- IS_PURE_STORAGE_VOLUME - Filter Pure Storage protection groups by type. Set to true to
return volume-level entries; set to false to return real
protection groups.
+mo:filter:db:table=cdm_pure_storage_protection_group
+mo:filter:db:column=is_volume
+mo:filter:db:index:key=NULL
- OPENSTACK_PROJECT_NATIVE_ID - Filter OpenStack projects by their native OpenStack project ID.
+mo:filter:db:table=cdm_openstack_project
+mo:filter:db:column=openstack_id
+mo:filter:db:index:key=openstack_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- VSPHERE_VCENTER_CONNECTION_STATUS - Filter VMware vCenters by their connection status
Supports values: "Disconnected", "Connected", "Refreshing",
"BadlyConfigured", "Deleting", "Remote".
+mo:filter:db:table=cdm_vmware_vcenter
+mo:filter:db:column=connection_status
+mo:filter:db:index:key=NULL
- AZURE_POSTGRES_FLEXIBLE_SERVER_RG_NAME - Filter Azure Postgres Flexible Servers on resource group name.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=native_resource_group_name
+mo:filter:db:index:not_needed
- AZURE_POSTGRES_FLEXIBLE_SERVER_SUBSCRIPTION_ID - Filter Azure Postgres Flexible Servers on subscription ID.
+mo:filter:db:table=managed_object
+mo:filter:db:column=parent_id
+mo:filter:db:index:key=parent_id_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- IS_RSC_CLUSTER - Companion to the CLUSTER_ID filter. When set, results also
include workloads on Rubrik-native clusters (workloads that
are not associated with a CDM cluster).
+mo:filter:db:table=N/A -- indicator filter; handled by CLUSTER_ID
+mo:filter:db:column=N/A
+mo:filter:db:index:key=NULL
- AWS_NATIVE_EC2_OUTPOST_ARN - Filter EC2 instances by AWS Outpost ARN.
+mo:filter:db:table=aws_native_ec2_instances
+mo:filter:db:column=outpost_arn
+mo:filter:db:index:key=outpost_arn_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AWS_NATIVE_EBS_OUTPOST_ARN - Filter EBS volumes by AWS Outpost ARN.
+mo:filter:db:table=aws_native_ebs_volumes
+mo:filter:db:column=outpost_arn
+mo:filter:db:index:key=outpost_arn_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- OPENSTACK_IMAGE_PROJECT_ID - Filter OpenStack images by the ID of the parent OpenStack project.
Can be combined with OPENSTACK_IMAGE_REGION_ID to filter by both.
+mo:filter:db:table=managed_hierarchy_descendant
+mo:filter:db:column=descendant_id
+mo:filter:db:column=ancestor_id
+mo:filter:db:index:key=descendant_ancestor_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- OPENSTACK_IMAGE_REGION_ID - Filter OpenStack images by the ID of the parent OpenStack region.
Can be combined with OPENSTACK_IMAGE_PROJECT_ID to filter by both.
+mo:filter:db:table=managed_hierarchy_descendant
+mo:filter:db:column=descendant_id
+mo:filter:db:column=ancestor_id
+mo:filter:db:index:key=descendant_ancestor_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- HAS_OBJECT_BACKUP_WINDOW_OVERRIDE - Filter managed objects by whether they have an object-level backup
window override configured. true = only objects with overrides
configured; false = only objects without overrides; absent = no
filter (all objects).
+mo:filter:db:table=managed_object_to_backup_window_group
+mo:filter:db:column=managed_object_id
+mo:filter:db:index:key=UQ_ManagedObjectToBackupWindowGroup_ManagedObject
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- DOMAIN_CONTROLLER_HAS_AGENT - Filter Active Directory domain controllers by whether an RBS agent is
registered for the domain controller. Pass texts = ["true"] to keep
only domain controllers with an agent; ["false"] to return only
domain controllers without an agent.
+mo:filter:db:table=cdm_active_directory_domain_controller
+mo:filter:db:column=agent_uuid
+mo:filter:db:index:key=NULL // no index on agent_uuid
- IS_MYSQLDB_SYSTEM_DATABASE - Filter MySQL databases by whether they are system databases
(sys, mysql, information_schema, performance_schema, etc.).
+mo:filter:db:table=cdm_mysqldb_database
+mo:filter:db:column=is_system
+mo:filter:db:index:key=NULL // no index on is_system
- FUSION_COMPUTE_NETWORK_TYPE - Filter FusionCompute network objects by their network type. Pass
texts = ["PortGroup"] to keep only port groups (the only network kind
valid as a NIC attachment target on export / live mount); ["DVSwitch"]
to keep only distributed virtual switches. The CDM-side refresh
ingests both kinds into the same cdm_fusion_compute_network table,
so this filter is what callers use to scope the list to the right
kind for their use case.
+mo:filter:db:table=cdm_fusion_compute_network
+mo:filter:db:column=network_type
+mo:filter:db:index:key=NULL // no index on network_type; the list is small
- SANGFOR_NETWORK_TYPE - Filter Sangfor network objects by their network type. Pass
texts = ["classic"] to keep only classic networks, the kind a virtual
machine NIC binds to on export, or ["vpc"] to keep only VPC networks.
The CDM-side refresh ingests both kinds into the same
cdm_sangfor_network table.
+mo:filter:db:table=cdm_sangfor_network
+mo:filter:db:column=fid (join)
+mo:filter:db:index:key=fid
+mo:filter:db:index:unique=true
+mo:filter:db:column=network_type (filter)
+mo:filter:db:index:key=NULL
+reason: network_type is a NOT NULL two-value ENUM, too low-cardinality for an index to be selected; cdm_sangfor_network holds one row per classic VLAN group or dvswitch and one per VPC subnet across the account's Sangfor platforms (a few dozen per availability zone, at most ~10k per account per the Sangfor DB planning growth projection), so the optimizer scans every Sangfor network in the account once, not only those under the requested ancestor, and reaches managed_object and the hierarchy through primary-key lookups on fid
- POSTGRES_DB_CLUSTER_MODE - Filter PostgreSQL database clusters by cluster mode. Pass
texts = ["HA"] to keep only high-availability clusters, or
["STANDALONE"] to keep only single-instance clusters. Any cluster
that is not high-availability is treated as STANDALONE.
+mo:filter:db:table=cdm_postgres_db_cluster
+mo:filter:db:column=app_metadata
+mo:filter:db:index:key=NULL // cluster mode is a derived value; no index
- MARIADB_INSTANCE_ID - Filter the MariaDB Databases based on its Instance Id.
+mo:filter:db:table=cdm_mariadb_database
+mo:filter:db:column=parent_id
+mo:filter:db:index:key=parent_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- MARIADB_HOST_CONNECTION_STATUS - Filter MariaDB instances by their host connection status.
+mo:filter:db:table=cdm_mariadb_instance
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- MARIADB_DATABASE_CDM_ID - Filter MariaDB databases by their CDM-assigned identifier.
+mo:filter:db:table=cdm_mariadb_database
+mo:filter:db:column=id
+mo:filter:db:index:key=id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- DIRECTLY_PAUSED_SINCE - Filter objects whose direct object level pause started on or after
the timestamp in timeParam.
+mo:filter:db:table=blackout_window
+mo:filter:db:column=object_id (join)
+mo:filter:db:index:key=object_id_idx
+mo:filter:db:column=start_date (filter)
+mo:filter:db:index:key=NULL
- PROXMOX_NODE_RBS_CONFIGURED - Filter Proxmox nodes by Rubrik Backup Service configuration status.
No index on `rbs_configured` is required: `cdm_pve_node` is small
(bounded by per-cluster node count, typically a few hundred rows),
and the filter is always combined with the unique-keyed JOIN on
`managed_object.id = cdm_pve_node.fid`, so the filter scan is
already bounded by the JOIN's index lookup.
+mo:filter:db:table=cdm_pve_node
+mo:filter:db:column=rbs_configured
- PROXMOX_TAG_IS_REGISTERED - Filter Proxmox tags by whether they are registered on Rubrik CDM.
Passing both "true" and "false" applies no filter.
+mo:filter:db:table=cdm_pve_tag
+mo:filter:db:column=is_registered
+mo:filter:db:index:key=NULL
+reason: is_registered is a NOT NULL boolean, too low-cardinality for an index to be selected; cdm_pve_tag holds one row per Proxmox tag (typically ~100, at most ~1,000 per account), so the optimizer scans it once and reaches managed_object and the hierarchy through primary-key lookups
- POWER_PLATFORM_APP_PUBLISHER - Filter Power Platform apps by publisher (GUID).
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=publisher_id
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_APP_TYPE - Filter Power Platform apps by app type.
+mo:filter:db:table=managed_object
+mo:filter:db:column=object_type
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_APP_STATUS - Filter Power Platform apps by status.
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=status
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_PUBLISHER - Filter Power Platform flows by publisher (GUID).
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=publisher_id
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_TYPE - Filter Power Platform flows by flow type.
+mo:filter:db:table=managed_object
+mo:filter:db:column=object_type
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_STATUS - Filter Power Platform flows by status.
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=status
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_OWNER - Filter Power Platform flows by a case-insensitive prefix match on the
owner email.
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=owner_email
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- HYPERV_VM_BY_LINKED_NATIVE_TAG - Filter Hyper-V VMs by raw native tags from the source system
(e.g. SCVMM). The accompanying nativeTagFilterParams on Filter
carries the (source, nativeTagIds) pair. Source-agnostic so
future native tag sources work without API churn.
- HYPERV_VM_BY_SUBTYPE - Filter Hyper-V VMs by subtype (Hyper-V vs Azure Local).
Pass HypervVmSubtype enum names in texts.
- POWER_PLATFORM_APP_ID - Filter Power Platform apps by natural ID (the app's Power Platform GUID).
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=natural_id
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_ID - Filter Power Platform flows by natural ID (the flow's workflow GUID).
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=natural_id
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_APP_LAST_MODIFIED_AFTER - Filter Power Platform apps modified on or after the given timestamp.
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=last_modified_on
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_LAST_MODIFIED_AFTER - Filter Power Platform flows modified on or after the given timestamp.
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=last_modified_on
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_APP_OWNER - Filter Power Platform apps by a case-insensitive prefix match on the
owner email. The value is empty or null for model-driven apps, which
have no owner.
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=owner_email
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_APP_DISPLAY_NAME - Filter Power Platform apps by a case-insensitive prefix match on the
display name.
+mo:filter:db:table=saasapps_power_platform_apps
+mo:filter:db:column=display_name
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- POWER_PLATFORM_FLOW_DISPLAY_NAME - Filter Power Platform flows by a case-insensitive prefix match on the
display name.
+mo:filter:db:table=saasapps_power_platform_flows
+mo:filter:db:column=display_name
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~10k rows)
- SAASAPPS_IS_HIDDEN - Filter SaaS org objects by their is_hidden metadata flag. Hidden orgs
remain fully functional for backup, restore, refresh, and delete; only
UI visibility is affected. Stored in the saasapps_organizations.metadata
JSON column at path $.isHidden.
+mo:filter:db:table=saasapps_organizations
+mo:filter:db:column=metadata
+mo:filter:db:index:key=NULL // no matching index for is_hidden
- IS_INFRASTRUCTURE_ALERTS_ENABLED - Filters S3 buckets by whether infrastructure deletion alerts are enabled.
+mo:filter:db:table=crp_critical_resource
+mo:filter:db:column=snappable_fid
+mo:filter:db:column=is_critical
+mo:filter:db:index:key=uq_crp_critical_resource_snappable_fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- MYSQLDB_INSTANCE_CLUSTER_MODE - Filter MySQL instances by cluster mode. Pass texts = ["HA"] to keep
only high-availability instances, or ["STANDALONE"] to keep only
single-instance ones. Any instance that is not high-availability is
treated as STANDALONE.
+mo:filter:db:table=cdm_mysqldb_instance
+mo:filter:db:column=app_metadata
+mo:filter:db:index:key=NULL // cluster mode is a derived value; no index
- MARIADB_INSTANCE_CLUSTER_MODE - Filter MariaDB instances by cluster mode. Pass texts = ["HA"] to keep
only high-availability instances, or ["STANDALONE"] to keep only
single-instance ones. Any instance that is not high-availability is
treated as STANDALONE.
+mo:filter:db:table=cdm_mariadb_instance
+mo:filter:db:column=app_metadata
+mo:filter:db:index:key=NULL // cluster mode is a derived value; no index
- K8S_POSTGRES_DB_CLUSTER_STATUS - Filter Kubernetes PostgreSQL database clusters by status. Pass one or
more of OK, WARNING, ERROR and UNKNOWN. A cluster with no reported
status matches OK, and one with an unrecognized status matches UNKNOWN.
+Implementation: a NULL status column matches OK and any other value
+outside OK, WARNING and ERROR matches UNKNOWN, as the hierarchy
+handler shows them.
+mo:filter:db:table=cdm_k8s_postgres_db_cluster
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=status
+mo:filter:db:index:key=NULL // each managed object reaches its row through the unique fid index and status is checked on that row; the table holds one row per K8s Postgres DB cluster, so an index on status would not change the plan
- K8S_POSTGRES_DB_CLUSTER_DEPLOYMENT_MODEL - Filter Kubernetes PostgreSQL database clusters by deployment model. Pass
one or more of STANDALONE and CNPG.
+Implementation: matches the Standalone and CNPG strings CDM stores in
+deployment_model.
+mo:filter:db:table=cdm_k8s_postgres_db_cluster
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=deployment_model
+mo:filter:db:index:key=NULL // each managed object reaches its row through the unique fid index and deployment_model is checked on that row; the table holds one row per K8s Postgres DB cluster, so an index on deployment_model would not change the plan
- EC2_INSTANCE_VPC_ID - Filter EC2 instances by VPC ID.
+mo:filter:db:table=aws_native_ec2_instances
+mo:filter:db:column=vpc_id
+mo:filter:db:index:key=NULL
- RDS_INSTANCE_VPC_ID - Filter RDS instances by VPC ID.
+mo:filter:db:table=aws_native_rds_instances
+mo:filter:db:column=vpc_id
+mo:filter:db:index:key=NULL
- SAP_HANA_ENABLE_COMPRESSION - Filter SAP HANA databases by whether native backup compression is enabled.
+mo:filter:db:table=cdm_sap_hana_database
+mo:filter:db:column=info
+mo:filter:db:index:key=NULL
+reason: cdm_sap_hana_database is small per customer account
- D365_TABLE_LOGICAL_NAME - Filter by the D365 dataverse table logical name, the Dataverse API
name of the table. Matching is case-insensitive.
+mo:filter:db:table=saasapps_d365_power_platform_dataverse_tables
+mo:filter:db:column=logical_name
+mo:filter:db:index:key=NULL
+reason: table is small per customer account (~2.5k rows)
- RECOVERY_PLAN_LAST_RECOVERY_OUTCOME - Filter Recovery Plans by the most recent terminal recovery outcome.
Only blueprint-level rows are considered (parent_recovery_id IS NULL).
Plans with no recovery have no matching failover_summary row and are
excluded by the INNER JOIN -- NOT_EXIST is intentionally not a filterable
value; users filtering by outcome see only plans that have had at least
one completed recovery.
Uses a correlated MAX(created_at) subquery to select the latest terminal
(non-IN_PROGRESS) row per blueprint; this pattern is necessary because
a simple WHERE outcome IN (...) would match any row, not just the latest.
The composite index failover_summary_bp_outcome_idx on
(blueprint_id, parent_recovery_id, outcome, created_at) added in
migration m0278 enables an index-only scan for this subquery.
+mo:filter:db:table=failover_summary
+mo:filter:db:column=outcome
+mo:filter:db:index:key=NULL
+reason: correlated scalar subquery on failover_summary; no single index covers the full predicate
- M365_OBJECT_STATUS - Filter M365 objects by their derived object status. Texts accepts one
or more of "PROTECTED", "UNPROTECTED", "RELIC", "UNLICENSED"; an object
matches when its status is any of them.

Status is a single value per object, resolved in precedence order
RELIC > UNPROTECTED > UNLICENSED > PROTECTED, so the statuses partition
the result set rather than overlapping. Only Mailbox and OneDrive carry
licensing, so Sites and Teams are never UNLICENSED.
+mo:filter:db:table=managed_object
+mo:filter:db:column=is_archived
+mo:filter:db:index:key=NULL
+mo:filter:db:table=o365_mailboxes
+mo:filter:db:column=is_licensed
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:table=o365_onedrives
+mo:filter:db:column=is_licensed
+mo:filter:db:index:key=PRIMARY
+reason: joined on snappable_id, the primary key of both o365 tables
- SNAPSHOT_TYPE - Filter M365 objects having at least one unexpired snapshot of the given
type. Texts accepts one or more of "ON_DEMAND", "POLICY_BASED".
+mo:filter:db:table=snapshots
+mo:filter:db:column=is_on_demand_snapshot
+mo:filter:db:index:key=snappable_expiry_index
+reason: EXISTS subquery seeks by snappable_id and expiration_time, both leading columns of snappable_expiry_index
- SNAPSHOT_TIME_RANGE - Filter M365 objects having at least one unexpired snapshot taken within
a time window. Texts[0] is the RFC3339 start and Texts[1] the RFC3339
end, both inclusive.
+mo:filter:db:table=snapshots
+mo:filter:db:column=snapshot_time
+mo:filter:db:index:key=snappable_id_snapshot_time_idx
- NAME_OR_EMAIL_ADDRESS_PREFIX - Filter by name or email address of a Microsoft 365 user, matching
values that start with the specified prefix. Prefix counterpart of
NAME_OR_EMAIL_ADDRESS.
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=sort_by_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:table=managed_object
+mo:filter:db:column=mail_address
+mo:filter:db:index:key=mail_id_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- O365_SITE_NAME_PREFIX - Filter top-level SharePoint sites in Microsoft 365 whose name starts
with the specified prefix. Prefix counterpart of O365_SITE_NAME_OR_URL;
does not match the site URL.
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=sort_by_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- IRISDB_CONNECTION_STATUS - Filter IRIS DB instances by the Rubrik Backup Service (RBS)
connection status of their host.
+mo:filter:db:table=cdm_irisdb_instance
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- IRISDB_HOST_ID - Filter IRIS DB instances by host ID.
+mo:filter:db:table=cdm_irisdb_instance
+mo:filter:db:column=fid
+mo:filter:db:index:key=fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_host
+mo:filter:db:column=id
+mo:filter:db:index:key=id_index
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
- AZURE_COSMOS_NOSQL_CONTAINER_NAME_OR_NATIVE_ID - Filter Azure Cosmos NoSQL containers by native ID or name.
+mo:filter:db:table=cloud_native_resource
+mo:filter:db:column=native_uri,native_name
+mo:filter:db:index:key=native_uri_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_CONTAINER_DATABASE_NAME - Filter Azure Cosmos NoSQL containers by the name of their parent
database, denormalized onto the container as a property.
+mo:filter:db:table=cloud_native_object_properties
+mo:filter:db:column=property_value
+mo:filter:db:index:key=NULL
- AZURE_COSMOS_NOSQL_CONTAINER_ACCOUNT_NAME - Filter Azure Cosmos NoSQL containers by the name of their ancestor
account, denormalized onto the container as a property.
+mo:filter:db:table=cloud_native_object_properties
+mo:filter:db:column=property_value
+mo:filter:db:index:key=NULL
- AZURE_COSMOS_NOSQL_CONTAINER_CONTINUOUS_BACKUP_ENABLED - Filter Azure Cosmos NoSQL containers on whether the ancestor account
uses continuous backup. Use texts param with values "true" or "false".
+mo:filter:db:table=cloud_native_object_properties
+mo:filter:db:column=property_value
+mo:filter:db:index:key=NULL
- CONFLUENCE_SPACE_TYPE - Filter by the Confluence space type.
+mo:filter:db:table=saasapps_confluence_spaces
+mo:filter:db:column=space_type
+mo:filter:db:index:key=NULL // low-cardinality column, index not selective
- CLUSTER_MANAGEMENT_TYPE - Filter objects by who operates the Rubrik cluster they belong to. Use
the texts parameter with ClusterManagementType names stripped of their
MANAGEMENT_TYPE_ prefix: "RUBRIK_MANAGED" keeps objects on Rubrik
clusters that Rubrik operates on the customer's behalf, and
"SELF_MANAGED" keeps objects on Rubrik clusters that the customer
operates. Passing both places no restriction. An object whose Rubrik
cluster has no management type is treated as self-managed.
+mo:filter:db:table=clusters
+mo:filter:db:column=uuid
+mo:filter:db:index:key=uuid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=management_type
+mo:filter:db:index:key=NULL
+reason: clusters holds one row per registered cluster per account and the scan is already bounded by the unique-keyed join on clusters.uuid
- SECURITY_NOTIFICATION_MUTE_STATUS - Filter by whether the object is muted for either Threat Monitoring or
Anomaly Detection security notifications. Combine with `texts`:
texts = ["MUTED"] for the Muted bucket, texts = ["ACTIVE"] for the
Active bucket. Omit the filter entirely for "All". Gated on the
REL_ENABLE_DTA_OBJECT_MUTE feature flag; passing this filter for an
account where the flag is off is rejected.
+mo:filter:db:table=orion_threat_monitoring_muted_objects
+mo:filter:db:column=snappable_fid
+mo:filter:db:index:key=muted_objects_fid_unique_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=RadarSnappableConfigurations
+mo:filter:db:column=snappable_fid
+mo:filter:db:index:key=snappable_fid_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+reason: LEFT JOIN both tables (1:1 on unique snappable_fid); missing row = "not muted". Cost bounded like CLUSTER_MANAGEMENT_TYPE.
- AZURE_COSMOS_NOSQL_ACCOUNT_RG_NAME - Filter Azure Cosmos NoSQL accounts by the name of their resource group.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=native_resource_group_name
+mo:filter:db:index:key=native_resource_group_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_ACCOUNT_SUBSCRIPTION_ID - Filter Azure Cosmos NoSQL accounts by the Rubrik ID of their
subscription.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=azure_native_resource_groups_fk1
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_DATABASE_ACCOUNT_NAME - Filter Azure Cosmos NoSQL databases by the name of their parent account,
denormalized onto the database as a property.
+mo:filter:db:table=cloud_native_object_properties
+mo:filter:db:column=property_value
+mo:filter:db:index:key=NULL -- row reached per object via PK (object_id, property_key)
- AZURE_COSMOS_NOSQL_DATABASE_RG_NAME - Filter Azure Cosmos NoSQL databases by the name of the resource group
of their parent account.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=native_resource_group_name
+mo:filter:db:index:key=native_resource_group_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_DATABASE_SUBSCRIPTION_ID - Filter Azure Cosmos NoSQL databases by the Rubrik ID of the subscription
of their parent account.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=azure_native_resource_groups_fk1
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_CONTAINER_RG_NAME - Filter Azure Cosmos NoSQL containers by the name of the resource group
of the account that owns their parent database.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=native_resource_group_name
+mo:filter:db:index:key=native_resource_group_name_index
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- AZURE_COSMOS_NOSQL_CONTAINER_SUBSCRIPTION_ID - Filter Azure Cosmos NoSQL containers by the Rubrik ID of the
subscription of the account that owns their parent database.
+mo:filter:db:table=azure_native_resource_groups
+mo:filter:db:column=subscription_id
+mo:filter:db:index:key=azure_native_resource_groups_fk1
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- IRISDB_STORAGE_ARRAY_ID - Filter IRIS DB instances by the IDs of the storage arrays backing the
instance's volumes (up to 100 IDs), resolved via the array id on the
instance's storage spec.
+mo:filter:db:table=cdm_irisdb_instance
+mo:filter:db:column=storage_spec
+mo:filter:db:index:key=NULL
+mo:filter:db:table=cdm_storage_array
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=id
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=2
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+reason: cdm_storage_array.fid is unique (at most 100 rows matched via UNIQUE KEY fid) and cluster_mds_index_v2 narrows cdm_irisdb_instance to each matched array's cluster before evaluating json_extract
- ORACLE_DATA_GUARD_TYPE - Filter Oracle databases by Data Guard type. Texts takes one or both of
the CdmOracleDatabase.DataGuardType names NON_DATA_GUARD and
DATA_GUARD_MEMBER; any other value is rejected. A database with no Data
Guard type counts as NON_DATA_GUARD. Objects with no Oracle database
record are dropped from the result. Data Guard groups have one, so
restrict the object type to ORACLE_DATABASE to exclude them.
+mo:filter:db:table=cdm_oracle_db
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=data_guard_type
+mo:filter:db:index:key=NULL // low-cardinality column
- ORACLE_DB_NAME_OR_UNIQUE_NAME - Filter Oracle databases by a case-insensitive substring match on the
database name or the database unique name. Takes exactly one text of at
most 255 bytes. Objects with no Oracle database record are dropped from
the result. Data Guard groups have one, so restrict the object type to
ORACLE_DATABASE to exclude them.
+mo:filter:db:table=cdm_oracle_db
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=db_unique_name
+mo:filter:db:index:key=NULL // substring match cannot use an index
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=NULL // substring match cannot use sort_by_name_index
- ORACLE_HOST_PHYSICAL_HOST_ID - Filter Oracle hosts by the CDM ID of their physical host. Texts takes
one to 100 physical host CDM IDs, matched against
cdm_oracle_host.host_id.
+mo:filter:db:table=cdm_oracle_host
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:column=host_id
+mo:filter:db:index:key=host_id_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- GCP_SPANNER_DATABASE_NAME_OR_NATIVE_ID - Filter Spanner databases by name prefix.
- GCP_SPANNER_DATABASE_INSTANCE_ID - Filter Spanner databases by the Rubrik IDs of their parent instances.
- GCP_SPANNER_DATABASE_DIALECT - Filter Spanner databases by SQL dialect.
- INFRASTRUCTURE_MONITORING_STATUS - Filters S3 buckets, RDS instances and DynamoDB tables by their
Infrastructure Monitoring status. Texts are one or more
CrpMonitoringStatus value names, ORed. The filter adds nothing when the
account lacks the Critical Resource Protection entitlement.
+mo:filter:db:table=crp_critical_resource
+mo:filter:db:column=snappable_fid
+mo:filter:db:column=is_critical
+mo:filter:db:index:key=uq_crp_critical_resource_snappable_fid
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=managed_object_with_snappable_type
+mo:filter:db:column=id
+mo:filter:db:column=snappable_type
+mo:filter:db:column=effective_sla_id
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=aws_customer_features
+mo:filter:db:column=aws_account_id
+mo:filter:db:column=feature_id
+mo:filter:db:column=feature_status
+mo:filter:db:column=feature_regions_opted
+mo:filter:db:index:key=aws_customer_features_fk2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:table=lambda_crp_aws_regions
+mo:filter:db:column=aws_customer_feature_id
+mo:filter:db:column=region
+mo:filter:db:column=status
+mo:filter:db:index:key=crp_regions_feature_region_status_idx
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
- MSSQL_NETWORK_NAME - Filter SQL Server failover cluster (Windows cluster) objects by the
Virtual Network Name (VNN) of their non-archived SQL Server instances.
The VNN is the value SQL Server reports as @@SERVERNAME, which differs
from the Windows cluster name. Matches a cluster when any of its
instances' network names contains texts[0] as a substring.
+mo:filter:db:table=cdm_windows_cluster
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_mssql_instance
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=host_id
+mo:filter:db:column=network_name
+mo:filter:db:index:key=NULL
+reason: correlated EXISTS per cluster row, probed via the cluster_mds_index_v2 prefix (cluster_uuid). host_id and network_name are then checked on that cluster's instance rows only. The VNN is matched as a substring, the same way NAME matches, so a leading-wildcard LIKE is intended.
- MSSQL_FAILOVER_CLUSTER_NAME_OR_NETWORK_NAME - Filter SQL Server failover cluster (Windows cluster) objects whose name
or any non-archived instance's Virtual Network Name (VNN) contains
texts[0] as a substring. Lets a single search box match either name.
Clusters with no live instance still match by cluster name.
+mo:filter:db:table=managed_object
+mo:filter:db:column=name
+mo:filter:db:index:key=NULL
+mo:filter:db:table=cdm_windows_cluster
+mo:filter:db:column=fid
+mo:filter:db:index:key=PRIMARY
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=true
+mo:filter:db:table=cdm_mssql_instance
+mo:filter:db:column=cluster_uuid
+mo:filter:db:index:key=cluster_mds_index_v2
+mo:filter:db:index:seq=1
+mo:filter:db:index:type=BTREE
+mo:filter:db:index:unique=false
+mo:filter:db:column=host_id
+mo:filter:db:column=network_name
+mo:filter:db:index:key=NULL
+reason: name OR correlated EXISTS, evaluated per cluster row with no join fan-out or DISTINCT. The EXISTS probes cdm_mssql_instance via the cluster_mds_index_v2 prefix (cluster_uuid). Both terms are matched as substrings, the same way NAME matches, so a leading-wildcard LIKE is intended.
