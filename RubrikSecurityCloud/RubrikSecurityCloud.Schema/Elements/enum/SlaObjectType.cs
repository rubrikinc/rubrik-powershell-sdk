// SlaObjectType.cs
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
    public enum SlaObjectType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_OBJECT_TYPE")]
        ACTIVE_DIRECTORY_OBJECT_TYPE,

        [EnumMember(Value = "ANTHROPIC_OBJECT_TYPE")]
        ANTHROPIC_OBJECT_TYPE,

        [EnumMember(Value = "ATLASSIAN_JIRA_OBJECT_TYPE")]
        ATLASSIAN_JIRA_OBJECT_TYPE,

        [EnumMember(Value = "AWS_CONFIG_OBJECT_TYPE")]
        AWS_CONFIG_OBJECT_TYPE,

        [EnumMember(Value = "AWS_DYNAMODB_OBJECT_TYPE")]
        AWS_DYNAMODB_OBJECT_TYPE,

        [EnumMember(Value = "AWS_EC2_EBS_OBJECT_TYPE")]
        AWS_EC2_EBS_OBJECT_TYPE,

        [EnumMember(Value = "AWS_RDS_OBJECT_TYPE")]
        AWS_RDS_OBJECT_TYPE,

        [EnumMember(Value = "AWS_S3_OBJECT_TYPE")]
        AWS_S3_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_AD_OBJECT_TYPE")]
        AZURE_AD_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_BLOB_OBJECT_TYPE")]
        AZURE_BLOB_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_OBJECT_TYPE")]
        AZURE_COSMOS_NOSQL_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_DEVOPS_OBJECT_TYPE")]
        AZURE_DEVOPS_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_OBJECT_TYPE")]
        AZURE_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_POSTGRES_FLEXIBLE_SERVER_OBJECT_TYPE")]
        AZURE_POSTGRES_FLEXIBLE_SERVER_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_SQL_DATABASE_OBJECT_TYPE")]
        AZURE_SQL_DATABASE_OBJECT_TYPE,

        [EnumMember(Value = "AZURE_SQL_MANAGED_INSTANCE_OBJECT_TYPE")]
        AZURE_SQL_MANAGED_INSTANCE_OBJECT_TYPE,

        [EnumMember(Value = "CASSANDRA_OBJECT_TYPE")]
        CASSANDRA_OBJECT_TYPE,

        [EnumMember(Value = "D365_OBJECT_TYPE")]
        D365_OBJECT_TYPE,

        [EnumMember(Value = "DB2_OBJECT_TYPE")]
        DB2_OBJECT_TYPE,

        [EnumMember(Value = "ENTRA_CONNECT_OBJECT_TYPE")]
        ENTRA_CONNECT_OBJECT_TYPE,

        [EnumMember(Value = "EXCHANGE_OBJECT_TYPE")]
        EXCHANGE_OBJECT_TYPE,

        [EnumMember(Value = "FILESET_OBJECT_TYPE")]
        FILESET_OBJECT_TYPE,

        [EnumMember(Value = "FUSION_COMPUTE_OBJECT_TYPE")]
        FUSION_COMPUTE_OBJECT_TYPE,

        [EnumMember(Value = "GCP_ALLOY_DB_CLUSTER_OBJECT_TYPE")]
        GCP_ALLOY_DB_CLUSTER_OBJECT_TYPE,

        [EnumMember(Value = "GCP_BIGQUERY_OBJECT_TYPE")]
        GCP_BIGQUERY_OBJECT_TYPE,

        [EnumMember(Value = "GCP_CLOUD_SQL_OBJECT_TYPE")]
        GCP_CLOUD_SQL_OBJECT_TYPE,

        [EnumMember(Value = "GCP_GCS_BUCKET_OBJECT_TYPE")]
        GCP_GCS_BUCKET_OBJECT_TYPE,

        [EnumMember(Value = "GCP_OBJECT_TYPE")]
        GCP_OBJECT_TYPE,

        [EnumMember(Value = "GCP_SPANNER_OBJECT_TYPE")]
        GCP_SPANNER_OBJECT_TYPE,

        [EnumMember(Value = "GITHUB_OBJECT_TYPE")]
        GITHUB_OBJECT_TYPE,

        [EnumMember(Value = "GLUE_ICEBERG_TABLE_OBJECT_TYPE")]
        GLUE_ICEBERG_TABLE_OBJECT_TYPE,

        [EnumMember(Value = "GOOGLE_WORKSPACE_OBJECT_TYPE")]
        GOOGLE_WORKSPACE_OBJECT_TYPE,

        [EnumMember(Value = "HPE_VME_OBJECT_TYPE")]
        HPE_VME_OBJECT_TYPE,

        [EnumMember(Value = "HYPERV_OBJECT_TYPE")]
        HYPERV_OBJECT_TYPE,

        [EnumMember(Value = "INFORMIX_INSTANCE_OBJECT_TYPE")]
        INFORMIX_INSTANCE_OBJECT_TYPE,

        [EnumMember(Value = "IRISDB_INSTANCE_OBJECT_TYPE")]
        IRISDB_INSTANCE_OBJECT_TYPE,

        [EnumMember(Value = "K8S_OBJECT_TYPE")]
        K8S_OBJECT_TYPE,

        [EnumMember(Value = "K8S_POSTGRES_DB_CLUSTER_OBJECT_TYPE")]
        K8S_POSTGRES_DB_CLUSTER_OBJECT_TYPE,

        [EnumMember(Value = "KUPR_OBJECT_TYPE")]
        KUPR_OBJECT_TYPE,

        [EnumMember(Value = "M365_BACKUP_STORAGE_OBJECT_TYPE")]
        M365_BACKUP_STORAGE_OBJECT_TYPE,

        [EnumMember(Value = "M365_CONFIGS_OBJECT_TYPE")]
        M365_CONFIGS_OBJECT_TYPE,

        [EnumMember(Value = "MANAGED_VOLUME_OBJECT_TYPE")]
        MANAGED_VOLUME_OBJECT_TYPE,

        [EnumMember(Value = "MARIADB_OBJECT_TYPE")]
        MARIADB_OBJECT_TYPE,

        [EnumMember(Value = "MONGODB_OBJECT_TYPE")]
        MONGODB_OBJECT_TYPE,

        [EnumMember(Value = "MONGO_OBJECT_TYPE")]
        MONGO_OBJECT_TYPE,

        [EnumMember(Value = "MSSQL_OBJECT_TYPE")]
        MSSQL_OBJECT_TYPE,

        [EnumMember(Value = "MYSQLDB_OBJECT_TYPE")]
        MYSQLDB_OBJECT_TYPE,

        [EnumMember(Value = "NAS_OBJECT_TYPE")]
        NAS_OBJECT_TYPE,

        [EnumMember(Value = "NCD_OBJECT_TYPE")]
        NCD_OBJECT_TYPE,

        [EnumMember(Value = "NUTANIX_OBJECT_TYPE")]
        NUTANIX_OBJECT_TYPE,

        [EnumMember(Value = "O365_OBJECT_TYPE")]
        O365_OBJECT_TYPE,

        [EnumMember(Value = "OKTA_OBJECT_TYPE")]
        OKTA_OBJECT_TYPE,

        [EnumMember(Value = "OLVM_OBJECT_TYPE")]
        OLVM_OBJECT_TYPE,

        [EnumMember(Value = "OPENSTACK_OBJECT_TYPE")]
        OPENSTACK_OBJECT_TYPE,

        [EnumMember(Value = "ORACLE_OBJECT_TYPE")]
        ORACLE_OBJECT_TYPE,

        [EnumMember(Value = "PING_FEDERATE_OBJECT_TYPE")]
        PING_FEDERATE_OBJECT_TYPE,

        [EnumMember(Value = "POSTGRES_DB_CLUSTER_OBJECT_TYPE")]
        POSTGRES_DB_CLUSTER_OBJECT_TYPE,

        [EnumMember(Value = "POWER_PLATFORM_OBJECT_TYPE")]
        POWER_PLATFORM_OBJECT_TYPE,

        [EnumMember(Value = "PROXMOX_OBJECT_TYPE")]
        PROXMOX_OBJECT_TYPE,

        [EnumMember(Value = "PURE_STORAGE_OBJECT_TYPE")]
        PURE_STORAGE_OBJECT_TYPE,

        [EnumMember(Value = "RSC_TAG_OBJECT_TYPE")]
        RSC_TAG_OBJECT_TYPE,

        [EnumMember(Value = "S3_TABLES_ICEBERG_TABLE_OBJECT_TYPE")]
        S3_TABLES_ICEBERG_TABLE_OBJECT_TYPE,

        [EnumMember(Value = "SALESFORCE_OBJECT_TYPE")]
        SALESFORCE_OBJECT_TYPE,

        [EnumMember(Value = "SANGFOR_OBJECT_TYPE")]
        SANGFOR_OBJECT_TYPE,

        [EnumMember(Value = "SAP_HANA_OBJECT_TYPE")]
        SAP_HANA_OBJECT_TYPE,

        [EnumMember(Value = "SNAPMIRROR_CLOUD_OBJECT_TYPE")]
        SNAPMIRROR_CLOUD_OBJECT_TYPE,

        [EnumMember(Value = "UNKNOWN_OBJECT_TYPE")]
        UNKNOWN_OBJECT_TYPE,

        [EnumMember(Value = "VCD_OBJECT_TYPE")]
        VCD_OBJECT_TYPE,

        [EnumMember(Value = "VOLUME_GROUP_OBJECT_TYPE")]
        VOLUME_GROUP_OBJECT_TYPE,

        [EnumMember(Value = "VSPHERE_OBJECT_TYPE")]
        VSPHERE_OBJECT_TYPE


    } // enum SlaObjectType

} // namespace RubrikSecurityCloud.Types