// ActivityObjectTypeEnum.cs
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
    public enum ActivityObjectTypeEnum
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DOMAIN")]
        ACTIVE_DIRECTORY_DOMAIN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DOMAIN_CONTROLLER")]
        ACTIVE_DIRECTORY_DOMAIN_CONTROLLER,

        [EnumMember(Value = "ACTIVE_DIRECTORY_FOREST")]
        ACTIVE_DIRECTORY_FOREST,

        [EnumMember(Value = "AGENT_CLOUD_MCP_SERVER")]
        AGENT_CLOUD_MCP_SERVER,

        [EnumMember(Value = "AGENT_CLOUD_POLICY")]
        AGENT_CLOUD_POLICY,

        [EnumMember(Value = "AGENT_CLOUD_REWIND_OBJECT")]
        AGENT_CLOUD_REWIND_OBJECT,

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

        [EnumMember(Value = "AWS_NATIVE_REGION")]
        AWS_NATIVE_REGION,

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

        [EnumMember(Value = "AZURE_LOCAL_SUBSCRIPTION")]
        AZURE_LOCAL_SUBSCRIPTION,

        [EnumMember(Value = "AZURE_NATIVE_REGION")]
        AZURE_NATIVE_REGION,

        [EnumMember(Value = "AZURE_NATIVE_RESOURCE_GROUP")]
        AZURE_NATIVE_RESOURCE_GROUP,

        [EnumMember(Value = "AZURE_POSTGRES_FLEXIBLE_SERVER")]
        AZURE_POSTGRES_FLEXIBLE_SERVER,

        [EnumMember(Value = "AZURE_STORAGE_ACCOUNT")]
        AZURE_STORAGE_ACCOUNT,

        [EnumMember(Value = "AppBlueprint")]
        APP_BLUEPRINT,

        [EnumMember(Value = "AppFlows")]
        APP_FLOWS,

        [EnumMember(Value = "AuthDomain")]
        AUTH_DOMAIN,

        [EnumMember(Value = "AwsAccount")]
        AWS_ACCOUNT,

        [EnumMember(Value = "AwsEventType")]
        AWS_EVENT_TYPE,

        [EnumMember(Value = "AwsNativeAccount")]
        AWS_NATIVE_ACCOUNT,

        [EnumMember(Value = "AwsNativeEbsVolume")]
        AWS_NATIVE_EBS_VOLUME,

        [EnumMember(Value = "AwsNativeEc2Instance")]
        AWS_NATIVE_EC2_INSTANCE,

        [EnumMember(Value = "AwsNativeRdsInstance")]
        AWS_NATIVE_RDS_INSTANCE,

        [EnumMember(Value = "AzureNativeDisk")]
        AZURE_NATIVE_DISK,

        [EnumMember(Value = "AzureNativeSubscription")]
        AZURE_NATIVE_SUBSCRIPTION,

        [EnumMember(Value = "AzureNativeVm")]
        AZURE_NATIVE_VM,

        [EnumMember(Value = "AzureSqlDatabase")]
        AZURE_SQL_DATABASE,

        [EnumMember(Value = "AzureSqlDatabaseServer")]
        AZURE_SQL_DATABASE_SERVER,

        [EnumMember(Value = "AzureSqlManagedInstance")]
        AZURE_SQL_MANAGED_INSTANCE,

        [EnumMember(Value = "AzureSqlManagedInstanceDatabase")]
        AZURE_SQL_MANAGED_INSTANCE_DATABASE,

        [EnumMember(Value = "CASSANDRA_COLUMN_FAMILY")]
        CASSANDRA_COLUMN_FAMILY,

        [EnumMember(Value = "CASSANDRA_KEYSPACE")]
        CASSANDRA_KEYSPACE,

        [EnumMember(Value = "CASSANDRA_SOURCE")]
        CASSANDRA_SOURCE,

        [EnumMember(Value = "CERTIFICATE_MANAGEMENT")]
        CERTIFICATE_MANAGEMENT,

        [EnumMember(Value = "CLOUD_ACCOUNT")]
        CLOUD_ACCOUNT,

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

        [EnumMember(Value = "CROSS_ACCOUNT_PAIR")]
        CROSS_ACCOUNT_PAIR,

        [EnumMember(Value = "CROWDSTRIKE_INTEGRATION")]
        CROWDSTRIKE_INTEGRATION,

        [EnumMember(Value = "CapacityBundle")]
        CAPACITY_BUNDLE,

        [EnumMember(Value = "Certificate")]
        CERTIFICATE,

        [EnumMember(Value = "CloudNativeVirtualMachine")]
        CLOUD_NATIVE_VIRTUAL_MACHINE,

        [EnumMember(Value = "CloudNativeVm")]
        CLOUD_NATIVE_VM,

        [EnumMember(Value = "Cluster")]
        CLUSTER,

        [EnumMember(Value = "ComputeInstance")]
        COMPUTE_INSTANCE,

        [EnumMember(Value = "D365_DATAVERSE_TABLE")]
        D365_DATAVERSE_TABLE,

        [EnumMember(Value = "D365_METADATA")]
        D365_METADATA,

        [EnumMember(Value = "D365_ORGANIZATION")]
        D365_ORGANIZATION,

        [EnumMember(Value = "DataLocation")]
        DATA_LOCATION,

        [EnumMember(Value = "Db2Database")]
        DB2_DATABASE,

        [EnumMember(Value = "Db2Instance")]
        DB2_INSTANCE,

        [EnumMember(Value = "ENCRYPTION_MANAGEMENT")]
        ENCRYPTION_MANAGEMENT,

        [EnumMember(Value = "Ec2Instance")]
        EC2_INSTANCE,

        [EnumMember(Value = "Envoy")]
        ENVOY,

        [EnumMember(Value = "ExchangeDatabase")]
        EXCHANGE_DATABASE,

        [EnumMember(Value = "Exocompute")]
        EXOCOMPUTE,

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

        [EnumMember(Value = "FailoverClusterApp")]
        FAILOVER_CLUSTER_APP,

        [EnumMember(Value = "GCP_ALLOY_DB_CLUSTER")]
        GCP_ALLOY_DB_CLUSTER,

        [EnumMember(Value = "GCP_BIG_QUERY_DATASET")]
        GCP_BIG_QUERY_DATASET,

        [EnumMember(Value = "GCP_CLOUD_SQL_INSTANCE")]
        GCP_CLOUD_SQL_INSTANCE,

        [EnumMember(Value = "GCP_GCS_BUCKET")]
        GCP_GCS_BUCKET,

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

        [EnumMember(Value = "GcpNativeGceInstance")]
        GCP_NATIVE_GCE_INSTANCE,

        [EnumMember(Value = "GcpNativeProject")]
        GCP_NATIVE_PROJECT,

        [EnumMember(Value = "HIGH_AVAILABILITY_POLICY")]
        HIGH_AVAILABILITY_POLICY,

        [EnumMember(Value = "HPE_VME_CLOUD")]
        HPE_VME_CLOUD,

        [EnumMember(Value = "HPE_VME_CLUSTER")]
        HPE_VME_CLUSTER,

        [EnumMember(Value = "HPE_VME_DATASTORE")]
        HPE_VME_DATASTORE,

        [EnumMember(Value = "HPE_VME_GROUP")]
        HPE_VME_GROUP,

        [EnumMember(Value = "HPE_VME_HOST")]
        HPE_VME_HOST,

        [EnumMember(Value = "HPE_VME_INSTANCE")]
        HPE_VME_INSTANCE,

        [EnumMember(Value = "HPE_VME_MANAGER")]
        HPE_VME_MANAGER,

        [EnumMember(Value = "HPE_VME_NETWORK")]
        HPE_VME_NETWORK,

        [EnumMember(Value = "HPE_VME_VIRTUAL_MACHINE")]
        HPE_VME_VIRTUAL_MACHINE,

        [EnumMember(Value = "Hdfs")]
        HDFS,

        [EnumMember(Value = "Host")]
        HOST,

        [EnumMember(Value = "HypervScvmm")]
        HYPERV_SCVMM,

        [EnumMember(Value = "HypervServer")]
        HYPERV_SERVER,

        [EnumMember(Value = "HypervVm")]
        HYPERV_VM,

        [EnumMember(Value = "IDP_AWS")]
        IDP_AWS,

        [EnumMember(Value = "IDP_ENTRA_ID")]
        IDP_ENTRA_ID,

        [EnumMember(Value = "IDP_LOCAL_AD")]
        IDP_LOCAL_AD,

        [EnumMember(Value = "IDP_ON_PREM_AD")]
        IDP_ON_PREM_AD,

        [EnumMember(Value = "IDP_SHAREPOINT")]
        IDP_SHAREPOINT,

        [EnumMember(Value = "INFORMIX_INSTANCE")]
        INFORMIX_INSTANCE,

        [EnumMember(Value = "INTEL_FEED")]
        INTEL_FEED,

        [EnumMember(Value = "IRISDB_INSTANCE")]
        IRISDB_INSTANCE,

        [EnumMember(Value = "JIRA_PROJECT")]
        JIRA_PROJECT,

        [EnumMember(Value = "JIRA_SETTINGS")]
        JIRA_SETTINGS,

        [EnumMember(Value = "JobInstance")]
        JOB_INSTANCE,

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

        [EnumMember(Value = "KMS_KEY_VAULT")]
        KMS_KEY_VAULT,

        [EnumMember(Value = "KuprCluster")]
        KUPR_CLUSTER,

        [EnumMember(Value = "KuprNamespace")]
        KUPR_NAMESPACE,

        [EnumMember(Value = "Ldap")]
        LDAP,

        [EnumMember(Value = "LinuxFileset")]
        LINUX_FILESET,

        [EnumMember(Value = "LinuxHost")]
        LINUX_HOST,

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

        [EnumMember(Value = "MARIADB_INSTANCE")]
        MARIADB_INSTANCE,

        [EnumMember(Value = "MICROSOFT_DEFENDER_INTEGRATION")]
        MICROSOFT_DEFENDER_INTEGRATION,

        [EnumMember(Value = "MONGODB_COLLECTION")]
        MONGODB_COLLECTION,

        [EnumMember(Value = "MONGODB_DATABASE")]
        MONGODB_DATABASE,

        [EnumMember(Value = "MONGODB_SOURCE")]
        MONGODB_SOURCE,

        [EnumMember(Value = "MONGO_COLLECTION")]
        MONGO_COLLECTION,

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

        [EnumMember(Value = "NAS_FILESET")]
        NAS_FILESET,

        [EnumMember(Value = "NUTANIX_ERA")]
        NUTANIX_ERA,

        [EnumMember(Value = "NUTANIX_PRISM_CENTRAL")]
        NUTANIX_PRISM_CENTRAL,

        [EnumMember(Value = "NasHost")]
        NAS_HOST,

        [EnumMember(Value = "NasSystem")]
        NAS_SYSTEM,

        [EnumMember(Value = "NutanixCluster")]
        NUTANIX_CLUSTER,

        [EnumMember(Value = "NutanixVm")]
        NUTANIX_VM,

        [EnumMember(Value = "O365Calendar")]
        O365_CALENDAR,

        [EnumMember(Value = "O365Group")]
        O365_GROUP,

        [EnumMember(Value = "O365Mailbox")]
        O365_MAILBOX,

        [EnumMember(Value = "O365Onedrive")]
        O365_ONEDRIVE,

        [EnumMember(Value = "O365Organization")]
        O365_ORGANIZATION,

        [EnumMember(Value = "O365SharePointDrive")]
        O365_SHARE_POINT_DRIVE,

        [EnumMember(Value = "O365SharePointList")]
        O365_SHARE_POINT_LIST,

        [EnumMember(Value = "O365Site")]
        O365_SITE,

        [EnumMember(Value = "O365Team")]
        O365_TEAM,

        [EnumMember(Value = "OAUTH_TOKEN")]
        OAUTH_TOKEN,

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

        [EnumMember(Value = "OLVM_VIRTUAL_MACHINE")]
        OLVM_VIRTUAL_MACHINE,

        [EnumMember(Value = "OPENSTACK_ENVIRONMENT")]
        OPENSTACK_ENVIRONMENT,

        [EnumMember(Value = "OPENSTACK_IMAGE")]
        OPENSTACK_IMAGE,

        [EnumMember(Value = "OPENSTACK_TAG")]
        OPENSTACK_TAG,

        [EnumMember(Value = "OPENSTACK_VIRTUAL_MACHINE")]
        OPENSTACK_VIRTUAL_MACHINE,

        [EnumMember(Value = "ORACLE_FAILOVER_CLUSTER")]
        ORACLE_FAILOVER_CLUSTER,

        [EnumMember(Value = "ORACLE_FAILOVER_SERVICE")]
        ORACLE_FAILOVER_SERVICE,

        [EnumMember(Value = "ORGANIZATION")]
        ORGANIZATION,

        [EnumMember(Value = "ORION_THREAT_HUNT")]
        ORION_THREAT_HUNT,

        [EnumMember(Value = "ObjectProtection")]
        OBJECT_PROTECTION,

        [EnumMember(Value = "Oracle")]
        ORACLE,

        [EnumMember(Value = "OracleDb")]
        ORACLE_DB,

        [EnumMember(Value = "OracleHost")]
        ORACLE_HOST,

        [EnumMember(Value = "OracleRac")]
        ORACLE_RAC,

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

        [EnumMember(Value = "POWER_PLATFORM_ORGANIZATION")]
        POWER_PLATFORM_ORGANIZATION,

        [EnumMember(Value = "PRINCIPAL_ACCESS_POLICY")]
        PRINCIPAL_ACCESS_POLICY,

        [EnumMember(Value = "PRINCIPAL_APP_ROLE")]
        PRINCIPAL_APP_ROLE,

        [EnumMember(Value = "PRINCIPAL_ASSUMABLE_IDENTITY")]
        PRINCIPAL_ASSUMABLE_IDENTITY,

        [EnumMember(Value = "PRINCIPAL_ATTRIBUTE_SCHEMA")]
        PRINCIPAL_ATTRIBUTE_SCHEMA,

        [EnumMember(Value = "PRINCIPAL_AU")]
        PRINCIPAL_AU,

        [EnumMember(Value = "PRINCIPAL_AUTHENTICATION_CONTEXT")]
        PRINCIPAL_AUTHENTICATION_CONTEXT,

        [EnumMember(Value = "PRINCIPAL_AUTHENTICATION_STRENGTH")]
        PRINCIPAL_AUTHENTICATION_STRENGTH,

        [EnumMember(Value = "PRINCIPAL_CERTIFICATE_TEMPLATE")]
        PRINCIPAL_CERTIFICATE_TEMPLATE,

        [EnumMember(Value = "PRINCIPAL_CLASS_SCHEMA")]
        PRINCIPAL_CLASS_SCHEMA,

        [EnumMember(Value = "PRINCIPAL_COMPUTER")]
        PRINCIPAL_COMPUTER,

        [EnumMember(Value = "PRINCIPAL_CONTACT")]
        PRINCIPAL_CONTACT,

        [EnumMember(Value = "PRINCIPAL_CONTAINER")]
        PRINCIPAL_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_CONTRACT")]
        PRINCIPAL_CONTRACT,

        [EnumMember(Value = "PRINCIPAL_CONTROL_ACCESS_RIGHT")]
        PRINCIPAL_CONTROL_ACCESS_RIGHT,

        [EnumMember(Value = "PRINCIPAL_DEVICE")]
        PRINCIPAL_DEVICE,

        [EnumMember(Value = "PRINCIPAL_DFS_LINK")]
        PRINCIPAL_DFS_LINK,

        [EnumMember(Value = "PRINCIPAL_DFS_NAMESPACE_V1")]
        PRINCIPAL_DFS_NAMESPACE_V1,

        [EnumMember(Value = "PRINCIPAL_DFS_NAMESPACE_V2")]
        PRINCIPAL_DFS_NAMESPACE_V2,

        [EnumMember(Value = "PRINCIPAL_DNS_NODE")]
        PRINCIPAL_DNS_NODE,

        [EnumMember(Value = "PRINCIPAL_DNS_ZONE")]
        PRINCIPAL_DNS_ZONE,

        [EnumMember(Value = "PRINCIPAL_DOMAIN_DNS")]
        PRINCIPAL_DOMAIN_DNS,

        [EnumMember(Value = "PRINCIPAL_EXTERNAL_ACCOUNT")]
        PRINCIPAL_EXTERNAL_ACCOUNT,

        [EnumMember(Value = "PRINCIPAL_EXTERNAL_PRINCIPAL")]
        PRINCIPAL_EXTERNAL_PRINCIPAL,

        [EnumMember(Value = "PRINCIPAL_FOREIGN_SECURITY_PRINCIPAL")]
        PRINCIPAL_FOREIGN_SECURITY_PRINCIPAL,

        [EnumMember(Value = "PRINCIPAL_GPO")]
        PRINCIPAL_GPO,

        [EnumMember(Value = "PRINCIPAL_GROUP")]
        PRINCIPAL_GROUP,

        [EnumMember(Value = "PRINCIPAL_INFRASTRUCTURE_UPDATE")]
        PRINCIPAL_INFRASTRUCTURE_UPDATE,

        [EnumMember(Value = "PRINCIPAL_INTER_SITE_TRANSPORT")]
        PRINCIPAL_INTER_SITE_TRANSPORT,

        [EnumMember(Value = "PRINCIPAL_INTER_SITE_TRANSPORT_CONTAINER")]
        PRINCIPAL_INTER_SITE_TRANSPORT_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_INVITATION")]
        PRINCIPAL_INVITATION,

        [EnumMember(Value = "PRINCIPAL_LICENSING_SITE_SETTINGS")]
        PRINCIPAL_LICENSING_SITE_SETTINGS,

        [EnumMember(Value = "PRINCIPAL_MSDS_QUOTA_CONTAINER")]
        PRINCIPAL_MSDS_QUOTA_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_MSDS_QUOTA_CONTROL")]
        PRINCIPAL_MSDS_QUOTA_CONTROL,

        [EnumMember(Value = "PRINCIPAL_MSKDS_PROV_ROOT_KEY")]
        PRINCIPAL_MSKDS_PROV_ROOT_KEY,

        [EnumMember(Value = "PRINCIPAL_NAMED_LOCATION")]
        PRINCIPAL_NAMED_LOCATION,

        [EnumMember(Value = "PRINCIPAL_NTDS_SITE_SETTINGS")]
        PRINCIPAL_NTDS_SITE_SETTINGS,

        [EnumMember(Value = "PRINCIPAL_NTFRS_SUBSCRIBER")]
        PRINCIPAL_NTFRS_SUBSCRIBER,

        [EnumMember(Value = "PRINCIPAL_OAUTH2_PERMISSION_GRANT")]
        PRINCIPAL_OAUTH2_PERMISSION_GRANT,

        [EnumMember(Value = "PRINCIPAL_ORG_WIDE")]
        PRINCIPAL_ORG_WIDE,

        [EnumMember(Value = "PRINCIPAL_OU")]
        PRINCIPAL_OU,

        [EnumMember(Value = "PRINCIPAL_PASSWORD_SETTINGS")]
        PRINCIPAL_PASSWORD_SETTINGS,

        [EnumMember(Value = "PRINCIPAL_PASSWORD_SETTINGS_CONTAINER")]
        PRINCIPAL_PASSWORD_SETTINGS_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_PKI_ENROLLMENT_SERVICE")]
        PRINCIPAL_PKI_ENROLLMENT_SERVICE,

        [EnumMember(Value = "PRINCIPAL_PRINT_QUEUE")]
        PRINCIPAL_PRINT_QUEUE,

        [EnumMember(Value = "PRINCIPAL_PUBLIC")]
        PRINCIPAL_PUBLIC,

        [EnumMember(Value = "PRINCIPAL_RID_MANAGER")]
        PRINCIPAL_RID_MANAGER,

        [EnumMember(Value = "PRINCIPAL_SERVER")]
        PRINCIPAL_SERVER,

        [EnumMember(Value = "PRINCIPAL_SERVERS_CONTAINER")]
        PRINCIPAL_SERVERS_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_SERVICE_ACCOUNT")]
        PRINCIPAL_SERVICE_ACCOUNT,

        [EnumMember(Value = "PRINCIPAL_SITE")]
        PRINCIPAL_SITE,

        [EnumMember(Value = "PRINCIPAL_SITE_LINK")]
        PRINCIPAL_SITE_LINK,

        [EnumMember(Value = "PRINCIPAL_SITE_LINK_BRIDGE")]
        PRINCIPAL_SITE_LINK_BRIDGE,

        [EnumMember(Value = "PRINCIPAL_SUBNET")]
        PRINCIPAL_SUBNET,

        [EnumMember(Value = "PRINCIPAL_SUBNET_CONTAINER")]
        PRINCIPAL_SUBNET_CONTAINER,

        [EnumMember(Value = "PRINCIPAL_SYSTEM_IDENTITY")]
        PRINCIPAL_SYSTEM_IDENTITY,

        [EnumMember(Value = "PRINCIPAL_TERMS_OF_USE")]
        PRINCIPAL_TERMS_OF_USE,

        [EnumMember(Value = "PRINCIPAL_TRUSTED_DOMAIN")]
        PRINCIPAL_TRUSTED_DOMAIN,

        [EnumMember(Value = "PRINCIPAL_VOLUME")]
        PRINCIPAL_VOLUME,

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

        [EnumMember(Value = "PolarisAccount")]
        POLARIS_ACCOUNT,

        [EnumMember(Value = "PublicCloudMachineInstance")]
        PUBLIC_CLOUD_MACHINE_INSTANCE,

        [EnumMember(Value = "REPLICATION_PAIR")]
        REPLICATION_PAIR,

        [EnumMember(Value = "RSC_CHILD_ACCOUNT")]
        RSC_CHILD_ACCOUNT,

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

        [EnumMember(Value = "SALESFORCE_METADATA")]
        SALESFORCE_METADATA,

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

        [EnumMember(Value = "SamlSso")]
        SAML_SSO,

        [EnumMember(Value = "SapHanaDb")]
        SAP_HANA_DB,

        [EnumMember(Value = "SapHanaSystem")]
        SAP_HANA_SYSTEM,

        [EnumMember(Value = "ShareFileset")]
        SHARE_FILESET,

        [EnumMember(Value = "SlaDomain")]
        SLA_DOMAIN,

        [EnumMember(Value = "SmbDomain")]
        SMB_DOMAIN,

        [EnumMember(Value = "SnapMirrorCloud")]
        SNAP_MIRROR_CLOUD,

        [EnumMember(Value = "StorageArray")]
        STORAGE_ARRAY,

        [EnumMember(Value = "StorageArrayVolumeGroup")]
        STORAGE_ARRAY_VOLUME_GROUP,

        [EnumMember(Value = "StorageLocation")]
        STORAGE_LOCATION,

        [EnumMember(Value = "Storm")]
        STORM,

        [EnumMember(Value = "SupportBundle")]
        SUPPORT_BUNDLE,

        [EnumMember(Value = "UnknownObjectType")]
        UNKNOWN_OBJECT_TYPE,

        [EnumMember(Value = "Upgrade")]
        UPGRADE,

        [EnumMember(Value = "User")]
        USER,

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

        [EnumMember(Value = "VMWARE_HOST")]
        VMWARE_HOST,

        [EnumMember(Value = "VMWARE_NAMESPACE")]
        VMWARE_NAMESPACE,

        [EnumMember(Value = "VMWARE_SUPERVISOR")]
        VMWARE_SUPERVISOR,

        [EnumMember(Value = "VMWARE_TAG")]
        VMWARE_TAG,

        [EnumMember(Value = "VMWARE_TAG_CATEGORY")]
        VMWARE_TAG_CATEGORY,

        [EnumMember(Value = "Vcd")]
        VCD,

        [EnumMember(Value = "VcdVapp")]
        VCD_VAPP,

        [EnumMember(Value = "Vcenter")]
        VCENTER,

        [EnumMember(Value = "VmwareComputeCluster")]
        VMWARE_COMPUTE_CLUSTER,

        [EnumMember(Value = "VmwareVm")]
        VMWARE_VM,

        [EnumMember(Value = "VolumeGroup")]
        VOLUME_GROUP,

        [EnumMember(Value = "WEBHOOK")]
        WEBHOOK,

        [EnumMember(Value = "WindowsFileset")]
        WINDOWS_FILESET,

        [EnumMember(Value = "WindowsHost")]
        WINDOWS_HOST


    } // enum ActivityObjectTypeEnum

} // namespace RubrikSecurityCloud.Types