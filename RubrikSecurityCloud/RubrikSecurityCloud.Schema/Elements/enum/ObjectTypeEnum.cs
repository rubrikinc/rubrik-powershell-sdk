// ObjectTypeEnum.cs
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
    public enum ObjectTypeEnum
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DOMAIN_CONTROLLER")]
        ACTIVE_DIRECTORY_DOMAIN_CONTROLLER,

        [EnumMember(Value = "ANTHROPIC_CHILD_ORG_SETTINGS")]
        ANTHROPIC_CHILD_ORG_SETTINGS,

        [EnumMember(Value = "ANTHROPIC_DEVICE")]
        ANTHROPIC_DEVICE,

        [EnumMember(Value = "ANTHROPIC_ORG_LOCAL_SESSIONS")]
        ANTHROPIC_ORG_LOCAL_SESSIONS,

        [EnumMember(Value = "ANTHROPIC_ORG_SETTINGS")]
        ANTHROPIC_ORG_SETTINGS,

        [EnumMember(Value = "ANTHROPIC_USER_CLAUDE_CHAT")]
        ANTHROPIC_USER_CLAUDE_CHAT,

        [EnumMember(Value = "AWS_NATIVE_CONFIG")]
        AWS_NATIVE_CONFIG,

        [EnumMember(Value = "AWS_NATIVE_DYNAMODB_TABLE")]
        AWS_NATIVE_DYNAMODB_TABLE,

        [EnumMember(Value = "AWS_NATIVE_S3_BUCKET")]
        AWS_NATIVE_S3_BUCKET,

        [EnumMember(Value = "AZURE_AD_DIRECTORY")]
        AZURE_AD_DIRECTORY,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_CONTAINER")]
        AZURE_COSMOS_NOSQL_CONTAINER,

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

        [EnumMember(Value = "AppBlueprint")]
        APP_BLUEPRINT,

        [EnumMember(Value = "AwsNativeEbsVolume")]
        AWS_NATIVE_EBS_VOLUME,

        [EnumMember(Value = "AwsNativeEc2Instance")]
        AWS_NATIVE_EC2_INSTANCE,

        [EnumMember(Value = "AwsNativeRdsInstance")]
        AWS_NATIVE_RDS_INSTANCE,

        [EnumMember(Value = "AzureNativeManagedDisk")]
        AZURE_NATIVE_MANAGED_DISK,

        [EnumMember(Value = "AzureNativeVm")]
        AZURE_NATIVE_VM,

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

        [EnumMember(Value = "CLOUD_DIRECT_NAS_SHARE")]
        CLOUD_DIRECT_NAS_SHARE,

        [EnumMember(Value = "CONFLUENCE_SPACE")]
        CONFLUENCE_SPACE,

        [EnumMember(Value = "D365_DATAVERSE_TABLE")]
        D365_DATAVERSE_TABLE,

        [EnumMember(Value = "D365_FIXED_OBJECT")]
        D365_FIXED_OBJECT,

        [EnumMember(Value = "Db2Database")]
        DB2_DATABASE,

        [EnumMember(Value = "ENTRA_CONNECT_SERVER")]
        ENTRA_CONNECT_SERVER,

        [EnumMember(Value = "Ec2Instance")]
        EC2_INSTANCE,

        [EnumMember(Value = "ExchangeDatabase")]
        EXCHANGE_DATABASE,

        [EnumMember(Value = "FUSION_COMPUTE_VIRTUAL_MACHINE")]
        FUSION_COMPUTE_VIRTUAL_MACHINE,

        [EnumMember(Value = "Fileset")]
        FILESET,

        [EnumMember(Value = "GCP_BIGQUERY_DATASET")]
        GCP_BIGQUERY_DATASET,

        [EnumMember(Value = "GCP_CLOUD_SQL_INSTANCE")]
        GCP_CLOUD_SQL_INSTANCE,

        [EnumMember(Value = "GCP_GCS_BUCKET")]
        GCP_GCS_BUCKET,

        [EnumMember(Value = "GCP_SPANNER_DATABASE")]
        GCP_SPANNER_DATABASE,

        [EnumMember(Value = "GITHUB_ORG_PACKAGES_FIXED_OBJECT")]
        GITHUB_ORG_PACKAGES_FIXED_OBJECT,

        [EnumMember(Value = "GITHUB_ORG_SETTINGS_FIXED_OBJECT")]
        GITHUB_ORG_SETTINGS_FIXED_OBJECT,

        [EnumMember(Value = "GITHUB_REPOSITORY")]
        GITHUB_REPOSITORY,

        [EnumMember(Value = "GLUE_ICEBERG_TABLE")]
        GLUE_ICEBERG_TABLE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_GROUPS_METADATA")]
        GOOGLE_WORKSPACE_GROUPS_METADATA,

        [EnumMember(Value = "GOOGLE_WORKSPACE_SHARED_DRIVE")]
        GOOGLE_WORKSPACE_SHARED_DRIVE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_USER_DRIVE")]
        GOOGLE_WORKSPACE_USER_DRIVE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_USER_MAILBOX")]
        GOOGLE_WORKSPACE_USER_MAILBOX,

        [EnumMember(Value = "GcpNativeDisk")]
        GCP_NATIVE_DISK,

        [EnumMember(Value = "GcpNativeGCEInstance")]
        GCP_NATIVE_GCE_INSTANCE,

        [EnumMember(Value = "HPE_VME_VIRTUAL_MACHINE")]
        HPE_VME_VIRTUAL_MACHINE,

        [EnumMember(Value = "Hdfs")]
        HDFS,

        [EnumMember(Value = "HypervVirtualMachine")]
        HYPERV_VIRTUAL_MACHINE,

        [EnumMember(Value = "INFORMIX_INSTANCE")]
        INFORMIX_INSTANCE,

        [EnumMember(Value = "IRISDB_INSTANCE")]
        IRISDB_INSTANCE,

        [EnumMember(Value = "JIRA_FIXED_OBJECT")]
        JIRA_FIXED_OBJECT,

        [EnumMember(Value = "JIRA_PROJECT")]
        JIRA_PROJECT,

        [EnumMember(Value = "K8S_POSTGRES_DB_CLUSTER")]
        K8S_POSTGRES_DB_CLUSTER,

        [EnumMember(Value = "K8S_PROTECTION_SET")]
        K8S_PROTECTION_SET,

        [EnumMember(Value = "K8S_VIRTUAL_MACHINE")]
        K8S_VIRTUAL_MACHINE,

        [EnumMember(Value = "KuprNamespace")]
        KUPR_NAMESPACE,

        [EnumMember(Value = "LinuxFileset")]
        LINUX_FILESET,

        [EnumMember(Value = "M365_BACKUP_STORAGE_MAILBOX")]
        M365_BACKUP_STORAGE_MAILBOX,

        [EnumMember(Value = "M365_BACKUP_STORAGE_ONEDRIVE")]
        M365_BACKUP_STORAGE_ONEDRIVE,

        [EnumMember(Value = "M365_BACKUP_STORAGE_SITE")]
        M365_BACKUP_STORAGE_SITE,

        [EnumMember(Value = "M365_CONFIGS_DEFENDER")]
        M365_CONFIGS_DEFENDER,

        [EnumMember(Value = "M365_CONFIGS_EXCHANGE")]
        M365_CONFIGS_EXCHANGE,

        [EnumMember(Value = "M365_CONFIGS_ONEDRIVE")]
        M365_CONFIGS_ONEDRIVE,

        [EnumMember(Value = "M365_CONFIGS_PURVIEW")]
        M365_CONFIGS_PURVIEW,

        [EnumMember(Value = "M365_CONFIGS_SHAREPOINT")]
        M365_CONFIGS_SHAREPOINT,

        [EnumMember(Value = "M365_CONFIGS_TEAMS")]
        M365_CONFIGS_TEAMS,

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

        [EnumMember(Value = "MONGO_SOURCE")]
        MONGO_SOURCE,

        [EnumMember(Value = "MYSQLDB_INSTANCE")]
        MYSQLDB_INSTANCE,

        [EnumMember(Value = "ManagedVolume")]
        MANAGED_VOLUME,

        [EnumMember(Value = "Mssql")]
        MSSQL,

        [EnumMember(Value = "MssqlDatabaseBatchMaintenance")]
        MSSQL_DATABASE_BATCH_MAINTENANCE,

        [EnumMember(Value = "NAS_FILESET")]
        NAS_FILESET,

        [EnumMember(Value = "NutanixVirtualMachine")]
        NUTANIX_VIRTUAL_MACHINE,

        [EnumMember(Value = "O365Calendar")]
        O365_CALENDAR,

        [EnumMember(Value = "O365File")]
        O365_FILE,

        [EnumMember(Value = "O365Mailbox")]
        O365_MAILBOX,

        [EnumMember(Value = "O365Onedrive")]
        O365_ONEDRIVE,

        [EnumMember(Value = "O365SharePointDrive")]
        O365_SHARE_POINT_DRIVE,

        [EnumMember(Value = "O365SharePointList")]
        O365_SHARE_POINT_LIST,

        [EnumMember(Value = "O365Site")]
        O365_SITE,

        [EnumMember(Value = "O365Teams")]
        O365_TEAMS,

        [EnumMember(Value = "OKTA_TENANT")]
        OKTA_TENANT,

        [EnumMember(Value = "OLVM_VIRTUAL_MACHINE")]
        OLVM_VIRTUAL_MACHINE,

        [EnumMember(Value = "OPENSTACK_VIRTUAL_MACHINE")]
        OPENSTACK_VIRTUAL_MACHINE,

        [EnumMember(Value = "ORACLE_DATA_GUARD_GROUP")]
        ORACLE_DATA_GUARD_GROUP,

        [EnumMember(Value = "OracleDatabase")]
        ORACLE_DATABASE,

        [EnumMember(Value = "PING_FEDERATE_CLUSTER")]
        PING_FEDERATE_CLUSTER,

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

        [EnumMember(Value = "POWER_PLATFORM_MODEL_DRIVEN_APP")]
        POWER_PLATFORM_MODEL_DRIVEN_APP,

        [EnumMember(Value = "PROXMOX_VIRTUAL_MACHINE")]
        PROXMOX_VIRTUAL_MACHINE,

        [EnumMember(Value = "PURE_STORAGE_PROTECTION_GROUP")]
        PURE_STORAGE_PROTECTION_GROUP,

        [EnumMember(Value = "RubrikEbsVolume")]
        RUBRIK_EBS_VOLUME,

        [EnumMember(Value = "RubrikEc2Instance")]
        RUBRIK_EC2_INSTANCE,

        [EnumMember(Value = "S3_TABLES_ICEBERG_TABLE")]
        S3_TABLES_ICEBERG_TABLE,

        [EnumMember(Value = "SALESFORCE_FIXED_OBJECT")]
        SALESFORCE_FIXED_OBJECT,

        [EnumMember(Value = "SALESFORCE_OBJECT")]
        SALESFORCE_OBJECT,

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

        [EnumMember(Value = "VcdVapp")]
        VCD_VAPP,

        [EnumMember(Value = "VmwareVirtualMachine")]
        VMWARE_VIRTUAL_MACHINE,

        [EnumMember(Value = "VolumeGroup")]
        VOLUME_GROUP,

        [EnumMember(Value = "WindowsFileset")]
        WINDOWS_FILESET,

        [EnumMember(Value = "WindowsVolumeGroup")]
        WINDOWS_VOLUME_GROUP


    } // enum ObjectTypeEnum

} // namespace RubrikSecurityCloud.Types