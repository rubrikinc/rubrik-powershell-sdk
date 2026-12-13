// HierarchyObjectTypeEnum.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace RubrikSecurityCloud.Types
{
    public enum HierarchyObjectTypeEnum
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DOMAIN")]
        ACTIVE_DIRECTORY_DOMAIN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DOMAIN_CONTROLLER")]
        ACTIVE_DIRECTORY_DOMAIN_CONTROLLER,

        [EnumMember(Value = "AGENT_CLOUD_POLICY")]
        AGENT_CLOUD_POLICY,

        [EnumMember(Value = "ANTHROPIC_CHILD_ORG")]
        ANTHROPIC_CHILD_ORG,

        [EnumMember(Value = "ANTHROPIC_CHILD_ORG_SETTINGS")]
        ANTHROPIC_CHILD_ORG_SETTINGS,

        [EnumMember(Value = "ANTHROPIC_CHILD_ORG_USER")]
        ANTHROPIC_CHILD_ORG_USER,

        [EnumMember(Value = "ANTHROPIC_DEVICE")]
        ANTHROPIC_DEVICE,

        [EnumMember(Value = "ANTHROPIC_ORG")]
        ANTHROPIC_ORG,

        [EnumMember(Value = "ANTHROPIC_ORG_LOCAL_SESSIONS")]
        ANTHROPIC_ORG_LOCAL_SESSIONS,

        [EnumMember(Value = "ANTHROPIC_ORG_SETTINGS")]
        ANTHROPIC_ORG_SETTINGS,

        [EnumMember(Value = "ANTHROPIC_USER_CLAUDE_CHAT")]
        ANTHROPIC_USER_CLAUDE_CHAT,

        [EnumMember(Value = "ATLASSIAN_SITE")]
        ATLASSIAN_SITE,

        [EnumMember(Value = "AUTH0_TENANT")]
        AUTH0_TENANT,

        [EnumMember(Value = "AWS_NATIVE_CONFIG")]
        AWS_NATIVE_CONFIG,

        [EnumMember(Value = "AWS_NATIVE_DYNAMODB_TABLE")]
        AWS_NATIVE_DYNAMODB_TABLE,

        [EnumMember(Value = "AWS_NATIVE_S3_BUCKET")]
        AWS_NATIVE_S3_BUCKET,

        [EnumMember(Value = "AZURE_AD_DIRECTORY")]
        AZURE_AD_DIRECTORY,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_ACCOUNT")]
        AZURE_COSMOS_NOSQL_ACCOUNT,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_CONTAINER")]
        AZURE_COSMOS_NOSQL_CONTAINER,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_DATABASE")]
        AZURE_COSMOS_NOSQL_DATABASE,

        [EnumMember(Value = "AZURE_DEVOPS_ORGANIZATION")]
        AZURE_DEVOPS_ORGANIZATION,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT")]
        AZURE_DEVOPS_PROJECT,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_ARTIFACTS_FIXED_OBJECT")]
        AZURE_DEVOPS_PROJECT_ARTIFACTS_FIXED_OBJECT,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_FIXED_OBJECT")]
        AZURE_DEVOPS_PROJECT_FIXED_OBJECT,

        [EnumMember(Value = "AZURE_DEVOPS_REPOSITORY")]
        AZURE_DEVOPS_REPOSITORY,

        [EnumMember(Value = "AZURE_POSTGRES_FLEXIBLE_SERVER")]
        AZURE_POSTGRES_FLEXIBLE_SERVER,

        [EnumMember(Value = "AZURE_SQL_DATABASE_DB")]
        AZURE_SQL_DATABASE_DB,

        [EnumMember(Value = "AZURE_SQL_MANAGED_INSTANCE_DB")]
        AZURE_SQL_MANAGED_INSTANCE_DB,

        [EnumMember(Value = "AZURE_STORAGE_ACCOUNT")]
        AZURE_STORAGE_ACCOUNT,

        [EnumMember(Value = "ActiveDirectoryForest")]
        ACTIVE_DIRECTORY_FOREST,

        [EnumMember(Value = "AllSubHierarchyType")]
        ALL_SUB_HIERARCHY_TYPE,

        [EnumMember(Value = "AppBlueprint")]
        APP_BLUEPRINT,

        [EnumMember(Value = "AwsNativeAccount")]
        AWS_NATIVE_ACCOUNT,

        [EnumMember(Value = "AwsNativeEbsVolume")]
        AWS_NATIVE_EBS_VOLUME,

        [EnumMember(Value = "AwsNativeEc2Instance")]
        AWS_NATIVE_EC2_INSTANCE,

        [EnumMember(Value = "AwsNativeRdsInstance")]
        AWS_NATIVE_RDS_INSTANCE,

        [EnumMember(Value = "AwsNativeRegion")]
        AWS_NATIVE_REGION,

        [EnumMember(Value = "AzureNativeManagedDisk")]
        AZURE_NATIVE_MANAGED_DISK,

        [EnumMember(Value = "AzureNativeRegion")]
        AZURE_NATIVE_REGION,

        [EnumMember(Value = "AzureNativeResourceGroup")]
        AZURE_NATIVE_RESOURCE_GROUP,

        [EnumMember(Value = "AzureNativeSubscription")]
        AZURE_NATIVE_SUBSCRIPTION,

        [EnumMember(Value = "AzureNativeVm")]
        AZURE_NATIVE_VM,

        [EnumMember(Value = "AzureSqlDatabaseServer")]
        AZURE_SQL_DATABASE_SERVER,

        [EnumMember(Value = "AzureSqlManagedInstanceServer")]
        AZURE_SQL_MANAGED_INSTANCE_SERVER,

        [EnumMember(Value = "Blueprint")]
        BLUEPRINT,

        [EnumMember(Value = "CASSANDRA_COLUMN_FAMILY")]
        CASSANDRA_COLUMN_FAMILY,

        [EnumMember(Value = "CASSANDRA_KEYSPACE")]
        CASSANDRA_KEYSPACE,

        [EnumMember(Value = "CASSANDRA_SOURCE")]
        CASSANDRA_SOURCE,

        [EnumMember(Value = "CLOUD_DIRECT_NAS_BUCKET")]
        CLOUD_DIRECT_NAS_BUCKET,

        [EnumMember(Value = "CLOUD_DIRECT_NAS_EXPORT")]
        CLOUD_DIRECT_NAS_EXPORT,

        [EnumMember(Value = "CLOUD_DIRECT_NAS_NAMESPACE")]
        CLOUD_DIRECT_NAS_NAMESPACE,

        [EnumMember(Value = "CLOUD_DIRECT_NAS_SHARE")]
        CLOUD_DIRECT_NAS_SHARE,

        [EnumMember(Value = "CLOUD_DIRECT_NAS_SYSTEM")]
        CLOUD_DIRECT_NAS_SYSTEM,

        [EnumMember(Value = "CONFLUENCE_SPACE")]
        CONFLUENCE_SPACE,

        [EnumMember(Value = "CloudNativeTagRule")]
        CLOUD_NATIVE_TAG_RULE,

        [EnumMember(Value = "D365_DATAVERSE_TABLE")]
        D365_DATAVERSE_TABLE,

        [EnumMember(Value = "D365_FIXED_OBJECT")]
        D365_FIXED_OBJECT,

        [EnumMember(Value = "D365_ORGANIZATION")]
        D365_ORGANIZATION,

        [EnumMember(Value = "Db2Database")]
        DB2_DATABASE,

        [EnumMember(Value = "Db2Instance")]
        DB2_INSTANCE,

        [EnumMember(Value = "ENTRA_CONNECT_SERVER")]
        ENTRA_CONNECT_SERVER,

        [EnumMember(Value = "EXCHANGE_DAG")]
        EXCHANGE_DAG,

        [EnumMember(Value = "EXCHANGE_HOST")]
        EXCHANGE_HOST,

        [EnumMember(Value = "EXCHANGE_SERVER")]
        EXCHANGE_SERVER,

        [EnumMember(Value = "Ec2Instance")]
        EC2_INSTANCE,

        [EnumMember(Value = "ExchangeDatabase")]
        EXCHANGE_DATABASE,

        [EnumMember(Value = "FAILOVER_CLUSTER_APP")]
        FAILOVER_CLUSTER_APP,

        [EnumMember(Value = "FUSION_COMPUTE_CLUSTER")]
        FUSION_COMPUTE_CLUSTER,

        [EnumMember(Value = "FUSION_COMPUTE_DATASTORE")]
        FUSION_COMPUTE_DATASTORE,

        [EnumMember(Value = "FUSION_COMPUTE_HOST")]
        FUSION_COMPUTE_HOST,

        [EnumMember(Value = "FUSION_COMPUTE_NETWORK")]
        FUSION_COMPUTE_NETWORK,

        [EnumMember(Value = "FUSION_COMPUTE_SITE")]
        FUSION_COMPUTE_SITE,

        [EnumMember(Value = "FUSION_COMPUTE_VIRTUAL_MACHINE")]
        FUSION_COMPUTE_VIRTUAL_MACHINE,

        [EnumMember(Value = "FUSION_COMPUTE_VRM")]
        FUSION_COMPUTE_VRM,

        [EnumMember(Value = "FeldsparSite")]
        FELDSPAR_SITE,

        [EnumMember(Value = "Fileset")]
        FILESET,

        [EnumMember(Value = "FilesetTemplate")]
        FILESET_TEMPLATE,

        [EnumMember(Value = "GCP_ALLOY_DB_CLUSTER")]
        GCP_ALLOY_DB_CLUSTER,

        [EnumMember(Value = "GCP_BIGQUERY_DATASET")]
        GCP_BIGQUERY_DATASET,

        [EnumMember(Value = "GCP_CLOUD_SQL_INSTANCE")]
        GCP_CLOUD_SQL_INSTANCE,

        [EnumMember(Value = "GCP_GCS_BUCKET")]
        GCP_GCS_BUCKET,

        [EnumMember(Value = "GCP_SPANNER_DATABASE")]
        GCP_SPANNER_DATABASE,

        [EnumMember(Value = "GCP_SPANNER_INSTANCE")]
        GCP_SPANNER_INSTANCE,

        [EnumMember(Value = "GITHUB_ORGANIZATION")]
        GITHUB_ORGANIZATION,

        [EnumMember(Value = "GITHUB_ORG_PACKAGES_FIXED_OBJECT")]
        GITHUB_ORG_PACKAGES_FIXED_OBJECT,

        [EnumMember(Value = "GITHUB_ORG_SETTINGS_FIXED_OBJECT")]
        GITHUB_ORG_SETTINGS_FIXED_OBJECT,

        [EnumMember(Value = "GITHUB_REPOSITORY")]
        GITHUB_REPOSITORY,

        [EnumMember(Value = "GLUE_ICEBERG_CATALOG")]
        GLUE_ICEBERG_CATALOG,

        [EnumMember(Value = "GLUE_ICEBERG_DATABASE")]
        GLUE_ICEBERG_DATABASE,

        [EnumMember(Value = "GLUE_ICEBERG_TABLE")]
        GLUE_ICEBERG_TABLE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_ADMIN_SETTINGS")]
        GOOGLE_WORKSPACE_ADMIN_SETTINGS,

        [EnumMember(Value = "GOOGLE_WORKSPACE_GROUP")]
        GOOGLE_WORKSPACE_GROUP,

        [EnumMember(Value = "GOOGLE_WORKSPACE_GROUPS_METADATA")]
        GOOGLE_WORKSPACE_GROUPS_METADATA,

        [EnumMember(Value = "GOOGLE_WORKSPACE_ORGANIZATION")]
        GOOGLE_WORKSPACE_ORGANIZATION,

        [EnumMember(Value = "GOOGLE_WORKSPACE_ORG_UNIT")]
        GOOGLE_WORKSPACE_ORG_UNIT,

        [EnumMember(Value = "GOOGLE_WORKSPACE_SHARED_DRIVE")]
        GOOGLE_WORKSPACE_SHARED_DRIVE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_USER")]
        GOOGLE_WORKSPACE_USER,

        [EnumMember(Value = "GOOGLE_WORKSPACE_USER_DRIVE")]
        GOOGLE_WORKSPACE_USER_DRIVE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_USER_MAILBOX")]
        GOOGLE_WORKSPACE_USER_MAILBOX,

        [EnumMember(Value = "GcpNativeDisk")]
        GCP_NATIVE_DISK,

        [EnumMember(Value = "GcpNativeGCEInstance")]
        GCP_NATIVE_GCE_INSTANCE,

        [EnumMember(Value = "GcpNativeProject")]
        GCP_NATIVE_PROJECT,

        [EnumMember(Value = "HOST_FAILOVER_CLUSTER")]
        HOST_FAILOVER_CLUSTER,

        [EnumMember(Value = "HPE_VME_CLOUD")]
        HPE_VME_CLOUD,

        [EnumMember(Value = "HPE_VME_CLUSTER")]
        HPE_VME_CLUSTER,

        [EnumMember(Value = "HPE_VME_GROUP")]
        HPE_VME_GROUP,

        [EnumMember(Value = "HPE_VME_HOST")]
        HPE_VME_HOST,

        [EnumMember(Value = "HPE_VME_INSTANCE")]
        HPE_VME_INSTANCE,

        [EnumMember(Value = "HPE_VME_MANAGER")]
        HPE_VME_MANAGER,

        [EnumMember(Value = "HPE_VME_VIRTUAL_MACHINE")]
        HPE_VME_VIRTUAL_MACHINE,

        [EnumMember(Value = "Hdfs")]
        HDFS,

        [EnumMember(Value = "HostShare")]
        HOST_SHARE,

        [EnumMember(Value = "HypervCluster")]
        HYPERV_CLUSTER,

        [EnumMember(Value = "HypervSCVMM")]
        HYPERV_SCVMM,

        [EnumMember(Value = "HypervServer")]
        HYPERV_SERVER,

        [EnumMember(Value = "HypervVirtualMachine")]
        HYPERV_VIRTUAL_MACHINE,

        [EnumMember(Value = "INFORMIX_INSTANCE")]
        INFORMIX_INSTANCE,

        [EnumMember(Value = "IRISDB_DATABASE")]
        IRISDB_DATABASE,

        [EnumMember(Value = "IRISDB_INSTANCE")]
        IRISDB_INSTANCE,

        [EnumMember(Value = "JIRA_FIXED_OBJECT")]
        JIRA_FIXED_OBJECT,

        [EnumMember(Value = "JIRA_PROJECT")]
        JIRA_PROJECT,

        [EnumMember(Value = "K8S_CLUSTER")]
        K8S_CLUSTER,

        [EnumMember(Value = "K8S_LABEL")]
        K8S_LABEL,

        [EnumMember(Value = "K8S_NAMESPACE_V2")]
        K8S_NAMESPACE_V2,

        [EnumMember(Value = "K8S_POSTGRES_DATABASE")]
        K8S_POSTGRES_DATABASE,

        [EnumMember(Value = "K8S_POSTGRES_DB_CLUSTER")]
        K8S_POSTGRES_DB_CLUSTER,

        [EnumMember(Value = "K8S_PROTECTION_SET")]
        K8S_PROTECTION_SET,

        [EnumMember(Value = "K8S_VIRTUAL_MACHINE")]
        K8S_VIRTUAL_MACHINE,

        [EnumMember(Value = "KuprCluster")]
        KUPR_CLUSTER,

        [EnumMember(Value = "KuprNamespace")]
        KUPR_NAMESPACE,

        [EnumMember(Value = "LinuxFileset")]
        LINUX_FILESET,

        [EnumMember(Value = "M365_BACKUP_STORAGE_GROUP")]
        M365_BACKUP_STORAGE_GROUP,

        [EnumMember(Value = "M365_BACKUP_STORAGE_MAILBOX")]
        M365_BACKUP_STORAGE_MAILBOX,

        [EnumMember(Value = "M365_BACKUP_STORAGE_ONEDRIVE")]
        M365_BACKUP_STORAGE_ONEDRIVE,

        [EnumMember(Value = "M365_BACKUP_STORAGE_ORG")]
        M365_BACKUP_STORAGE_ORG,

        [EnumMember(Value = "M365_BACKUP_STORAGE_SITE")]
        M365_BACKUP_STORAGE_SITE,

        [EnumMember(Value = "M365_BACKUP_STORAGE_USER")]
        M365_BACKUP_STORAGE_USER,

        [EnumMember(Value = "M365_CONFIGS_DEFENDER")]
        M365_CONFIGS_DEFENDER,

        [EnumMember(Value = "M365_CONFIGS_EXCHANGE")]
        M365_CONFIGS_EXCHANGE,

        [EnumMember(Value = "M365_CONFIGS_ONEDRIVE")]
        M365_CONFIGS_ONEDRIVE,

        [EnumMember(Value = "M365_CONFIGS_ORG")]
        M365_CONFIGS_ORG,

        [EnumMember(Value = "M365_CONFIGS_PURVIEW")]
        M365_CONFIGS_PURVIEW,

        [EnumMember(Value = "M365_CONFIGS_SHAREPOINT")]
        M365_CONFIGS_SHAREPOINT,

        [EnumMember(Value = "M365_CONFIGS_TEAMS")]
        M365_CONFIGS_TEAMS,

        [EnumMember(Value = "MANAGED_VOLUME_EXPORT")]
        MANAGED_VOLUME_EXPORT,

        [EnumMember(Value = "MARIADB_DATABASE")]
        MARIADB_DATABASE,

        [EnumMember(Value = "MARIADB_INSTANCE")]
        MARIADB_INSTANCE,

        [EnumMember(Value = "MONGODB_COLLECTION")]
        MONGODB_COLLECTION,

        [EnumMember(Value = "MONGODB_DATABASE")]
        MONGODB_DATABASE,

        [EnumMember(Value = "MONGODB_SOURCE")]
        MONGODB_SOURCE,

        [EnumMember(Value = "MONGO_COLLECTION")]
        MONGO_COLLECTION,

        [EnumMember(Value = "MONGO_COLLECTION_SET")]
        MONGO_COLLECTION_SET,

        [EnumMember(Value = "MONGO_DATABASE")]
        MONGO_DATABASE,

        [EnumMember(Value = "MONGO_DB")]
        MONGO_DB,

        [EnumMember(Value = "MONGO_SOURCE")]
        MONGO_SOURCE,

        [EnumMember(Value = "MSSQL_HOST")]
        MSSQL_HOST,

        [EnumMember(Value = "MYSQLDB_DATABASE")]
        MYSQLDB_DATABASE,

        [EnumMember(Value = "MYSQLDB_INSTANCE")]
        MYSQLDB_INSTANCE,

        [EnumMember(Value = "ManagedVolume")]
        MANAGED_VOLUME,

        [EnumMember(Value = "Mssql")]
        MSSQL,

        [EnumMember(Value = "MssqlAvailabilityGroup")]
        MSSQL_AVAILABILITY_GROUP,

        [EnumMember(Value = "MssqlDatabaseBatchMaintenance")]
        MSSQL_DATABASE_BATCH_MAINTENANCE,

        [EnumMember(Value = "MssqlInstance")]
        MSSQL_INSTANCE,

        [EnumMember(Value = "NAS_FILESET")]
        NAS_FILESET,

        [EnumMember(Value = "NUTANIX_CATEGORY")]
        NUTANIX_CATEGORY,

        [EnumMember(Value = "NUTANIX_CATEGORY_VALUE")]
        NUTANIX_CATEGORY_VALUE,

        [EnumMember(Value = "NUTANIX_ERA")]
        NUTANIX_ERA,

        [EnumMember(Value = "NUTANIX_PRISM_CENTRAL")]
        NUTANIX_PRISM_CENTRAL,

        [EnumMember(Value = "NasNamespace")]
        NAS_NAMESPACE,

        [EnumMember(Value = "NasShare")]
        NAS_SHARE,

        [EnumMember(Value = "NasSystem")]
        NAS_SYSTEM,

        [EnumMember(Value = "NasVolume")]
        NAS_VOLUME,

        [EnumMember(Value = "NutanixCluster")]
        NUTANIX_CLUSTER,

        [EnumMember(Value = "NutanixVirtualMachine")]
        NUTANIX_VIRTUAL_MACHINE,

        [EnumMember(Value = "O365Calendar")]
        O365_CALENDAR,

        [EnumMember(Value = "O365File")]
        O365_FILE,

        [EnumMember(Value = "O365Group")]
        O365_GROUP,

        [EnumMember(Value = "O365Mailbox")]
        O365_MAILBOX,

        [EnumMember(Value = "O365Onedrive")]
        O365_ONEDRIVE,

        [EnumMember(Value = "O365Org")]
        O365_ORG,

        [EnumMember(Value = "O365SharePointDrive")]
        O365_SHARE_POINT_DRIVE,

        [EnumMember(Value = "O365SharePointList")]
        O365_SHARE_POINT_LIST,

        [EnumMember(Value = "O365Site")]
        O365_SITE,

        [EnumMember(Value = "O365Teams")]
        O365_TEAMS,

        [EnumMember(Value = "O365User")]
        O365_USER,

        [EnumMember(Value = "OKTA_TENANT")]
        OKTA_TENANT,

        [EnumMember(Value = "OLVM_COMPUTE_CLUSTER")]
        OLVM_COMPUTE_CLUSTER,

        [EnumMember(Value = "OLVM_DATACENTER")]
        OLVM_DATACENTER,

        [EnumMember(Value = "OLVM_HOST")]
        OLVM_HOST,

        [EnumMember(Value = "OLVM_MANAGER")]
        OLVM_MANAGER,

        [EnumMember(Value = "OLVM_TAG")]
        OLVM_TAG,

        [EnumMember(Value = "OLVM_VIRTUAL_MACHINE")]
        OLVM_VIRTUAL_MACHINE,

        [EnumMember(Value = "OPENSTACK_AVAILABILITY_ZONE")]
        OPENSTACK_AVAILABILITY_ZONE,

        [EnumMember(Value = "OPENSTACK_DOMAIN")]
        OPENSTACK_DOMAIN,

        [EnumMember(Value = "OPENSTACK_ENVIRONMENT")]
        OPENSTACK_ENVIRONMENT,

        [EnumMember(Value = "OPENSTACK_HOST")]
        OPENSTACK_HOST,

        [EnumMember(Value = "OPENSTACK_IMAGE")]
        OPENSTACK_IMAGE,

        [EnumMember(Value = "OPENSTACK_PROJECT")]
        OPENSTACK_PROJECT,

        [EnumMember(Value = "OPENSTACK_REGION")]
        OPENSTACK_REGION,

        [EnumMember(Value = "OPENSTACK_TAG")]
        OPENSTACK_TAG,

        [EnumMember(Value = "OPENSTACK_VIRTUAL_MACHINE")]
        OPENSTACK_VIRTUAL_MACHINE,

        [EnumMember(Value = "ORACLE_DATA_GUARD_GROUP")]
        ORACLE_DATA_GUARD_GROUP,

        [EnumMember(Value = "ORACLE_FAILOVER_CLUSTER")]
        ORACLE_FAILOVER_CLUSTER,

        [EnumMember(Value = "ORACLE_FAILOVER_SERVICE")]
        ORACLE_FAILOVER_SERVICE,

        [EnumMember(Value = "ORCHESTRATED_APPLICATION_RECOVERY_BLUEPRINT")]
        ORCHESTRATED_APPLICATION_RECOVERY_BLUEPRINT,

        [EnumMember(Value = "ORCHESTRATED_APPLICATION_RECOVERY_PLAN")]
        ORCHESTRATED_APPLICATION_RECOVERY_PLAN,

        [EnumMember(Value = "OracleDatabase")]
        ORACLE_DATABASE,

        [EnumMember(Value = "OracleHost")]
        ORACLE_HOST,

        [EnumMember(Value = "OracleRac")]
        ORACLE_RAC,

        [EnumMember(Value = "PING_FEDERATE_CLUSTER")]
        PING_FEDERATE_CLUSTER,

        [EnumMember(Value = "POSTGRES_DATABASE")]
        POSTGRES_DATABASE,

        [EnumMember(Value = "POSTGRES_DB_CLUSTER")]
        POSTGRES_DB_CLUSTER,

        [EnumMember(Value = "POWER_PLATFORM_AI_FLOW")]
        POWER_PLATFORM_AI_FLOW,

        [EnumMember(Value = "POWER_PLATFORM_BUSINESS_PROCESS_FLOW")]
        POWER_PLATFORM_BUSINESS_PROCESS_FLOW,

        [EnumMember(Value = "POWER_PLATFORM_BUSINESS_RULE")]
        POWER_PLATFORM_BUSINESS_RULE,

        [EnumMember(Value = "POWER_PLATFORM_CANVAS_APP")]
        POWER_PLATFORM_CANVAS_APP,

        [EnumMember(Value = "POWER_PLATFORM_CLASSIC_WORKFLOW")]
        POWER_PLATFORM_CLASSIC_WORKFLOW,

        [EnumMember(Value = "POWER_PLATFORM_CLOUD_FLOW")]
        POWER_PLATFORM_CLOUD_FLOW,

        [EnumMember(Value = "POWER_PLATFORM_CUSTOM_ACTION")]
        POWER_PLATFORM_CUSTOM_ACTION,

        [EnumMember(Value = "POWER_PLATFORM_DESKTOP_FLOW")]
        POWER_PLATFORM_DESKTOP_FLOW,

        [EnumMember(Value = "POWER_PLATFORM_DIALOG")]
        POWER_PLATFORM_DIALOG,

        [EnumMember(Value = "POWER_PLATFORM_ENVIRONMENT")]
        POWER_PLATFORM_ENVIRONMENT,

        [EnumMember(Value = "POWER_PLATFORM_MODEL_DRIVEN_APP")]
        POWER_PLATFORM_MODEL_DRIVEN_APP,

        [EnumMember(Value = "PROXMOX_CLUSTER")]
        PROXMOX_CLUSTER,

        [EnumMember(Value = "PROXMOX_ENVIRONMENT")]
        PROXMOX_ENVIRONMENT,

        [EnumMember(Value = "PROXMOX_NODE")]
        PROXMOX_NODE,

        [EnumMember(Value = "PROXMOX_TAG")]
        PROXMOX_TAG,

        [EnumMember(Value = "PROXMOX_VIRTUAL_MACHINE")]
        PROXMOX_VIRTUAL_MACHINE,

        [EnumMember(Value = "PURE_STORAGE_ARRAY")]
        PURE_STORAGE_ARRAY,

        [EnumMember(Value = "PURE_STORAGE_PROTECTION_GROUP")]
        PURE_STORAGE_PROTECTION_GROUP,

        [EnumMember(Value = "PURE_STORAGE_VOLUME")]
        PURE_STORAGE_VOLUME,

        [EnumMember(Value = "PhysicalHost")]
        PHYSICAL_HOST,

        [EnumMember(Value = "RSC_TAG")]
        RSC_TAG,

        [EnumMember(Value = "RubrikEbsVolume")]
        RUBRIK_EBS_VOLUME,

        [EnumMember(Value = "RubrikEc2Instance")]
        RUBRIK_EC2_INSTANCE,

        [EnumMember(Value = "S3_TABLES_ICEBERG_CATALOG")]
        S3_TABLES_ICEBERG_CATALOG,

        [EnumMember(Value = "S3_TABLES_ICEBERG_NAMESPACE")]
        S3_TABLES_ICEBERG_NAMESPACE,

        [EnumMember(Value = "S3_TABLES_ICEBERG_TABLE")]
        S3_TABLES_ICEBERG_TABLE,

        [EnumMember(Value = "SALESFORCE_FIXED_OBJECT")]
        SALESFORCE_FIXED_OBJECT,

        [EnumMember(Value = "SALESFORCE_OBJECT")]
        SALESFORCE_OBJECT,

        [EnumMember(Value = "SALESFORCE_ORGANIZATION")]
        SALESFORCE_ORGANIZATION,

        [EnumMember(Value = "SANGFOR_AVAILABILITY_ZONE")]
        SANGFOR_AVAILABILITY_ZONE,

        [EnumMember(Value = "SANGFOR_CLUSTER")]
        SANGFOR_CLUSTER,

        [EnumMember(Value = "SANGFOR_DATASTORE")]
        SANGFOR_DATASTORE,

        [EnumMember(Value = "SANGFOR_HOST")]
        SANGFOR_HOST,

        [EnumMember(Value = "SANGFOR_NETWORK")]
        SANGFOR_NETWORK,

        [EnumMember(Value = "SANGFOR_SCP")]
        SANGFOR_SCP,

        [EnumMember(Value = "SANGFOR_VIRTUAL_MACHINE")]
        SANGFOR_VIRTUAL_MACHINE,

        [EnumMember(Value = "SAP_HANA_SYSTEM")]
        SAP_HANA_SYSTEM,

        [EnumMember(Value = "SapHanaDatabase")]
        SAP_HANA_DATABASE,

        [EnumMember(Value = "ShareFileset")]
        SHARE_FILESET,

        [EnumMember(Value = "SnapMirrorCloud")]
        SNAP_MIRROR_CLOUD,

        [EnumMember(Value = "StorageArrayVolumeGroup")]
        STORAGE_ARRAY_VOLUME_GROUP,

        [EnumMember(Value = "VCFA_APPLIANCE")]
        VCFA_APPLIANCE,

        [EnumMember(Value = "VCFA_ORG")]
        VCFA_ORG,

        [EnumMember(Value = "VCFA_PROJECT")]
        VCFA_PROJECT,

        [EnumMember(Value = "VCFA_REGION")]
        VCFA_REGION,

        [EnumMember(Value = "VCF_FLEET")]
        VCF_FLEET,

        [EnumMember(Value = "VCF_INSTANCE")]
        VCF_INSTANCE,

        [EnumMember(Value = "VSPHERE_CONTENT_LIBRARY")]
        VSPHERE_CONTENT_LIBRARY,

        [EnumMember(Value = "VSPHERE_DATACENTER_FOLDER")]
        VSPHERE_DATACENTER_FOLDER,

        [EnumMember(Value = "VSPHERE_DATASTORE_CLUSTER")]
        VSPHERE_DATASTORE_CLUSTER,

        [EnumMember(Value = "VSPHERE_NAMESPACE")]
        VSPHERE_NAMESPACE,

        [EnumMember(Value = "VSPHERE_SUPERVISOR")]
        VSPHERE_SUPERVISOR,

        [EnumMember(Value = "VSPHERE_VIRTUAL_DISK")]
        VSPHERE_VIRTUAL_DISK,

        [EnumMember(Value = "VSphereComputeCluster")]
        VSPHERE_COMPUTE_CLUSTER,

        [EnumMember(Value = "VSphereDatacenter")]
        VSPHERE_DATACENTER,

        [EnumMember(Value = "VSphereDatastore")]
        VSPHERE_DATASTORE,

        [EnumMember(Value = "VSphereFolder")]
        VSPHERE_FOLDER,

        [EnumMember(Value = "VSphereHost")]
        VSPHERE_HOST,

        [EnumMember(Value = "VSphereNetwork")]
        VSPHERE_NETWORK,

        [EnumMember(Value = "VSphereResourcePool")]
        VSPHERE_RESOURCE_POOL,

        [EnumMember(Value = "VSphereTag")]
        VSPHERE_TAG,

        [EnumMember(Value = "VSphereTagCategory")]
        VSPHERE_TAG_CATEGORY,

        [EnumMember(Value = "VSphereVCenter")]
        VSPHERE_VCENTER,

        [EnumMember(Value = "Vcd")]
        VCD,

        [EnumMember(Value = "VcdCatalog")]
        VCD_CATALOG,

        [EnumMember(Value = "VcdOrg")]
        VCD_ORG,

        [EnumMember(Value = "VcdOrgVdc")]
        VCD_ORG_VDC,

        [EnumMember(Value = "VcdVapp")]
        VCD_VAPP,

        [EnumMember(Value = "VcdVimServer")]
        VCD_VIM_SERVER,

        [EnumMember(Value = "VmwareVirtualMachine")]
        VMWARE_VIRTUAL_MACHINE,

        [EnumMember(Value = "VolumeGroup")]
        VOLUME_GROUP,

        [EnumMember(Value = "WindowsCluster")]
        WINDOWS_CLUSTER,

        [EnumMember(Value = "WindowsFileset")]
        WINDOWS_FILESET,

        [EnumMember(Value = "WindowsVolumeGroup")]
        WINDOWS_VOLUME_GROUP


    } // enum HierarchyObjectTypeEnum

} // namespace RubrikSecurityCloud.Types