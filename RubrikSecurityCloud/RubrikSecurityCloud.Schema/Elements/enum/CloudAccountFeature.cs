// CloudAccountFeature.cs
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
    public enum CloudAccountFeature
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ALL")]
        ALL,

        [EnumMember(Value = "ALLOY_DB_PROTECTION")]
        ALLOY_DB_PROTECTION,

        [EnumMember(Value = "APP_FLOWS")]
        APP_FLOWS,

        [EnumMember(Value = "ARCHIVAL")]
        ARCHIVAL,

        [EnumMember(Value = "AWS_CONFIG_PROTECTION")]
        AWS_CONFIG_PROTECTION,

        [EnumMember(Value = "AWS_KMS_KEY_SHARING")]
        AWS_KMS_KEY_SHARING,

        [EnumMember(Value = "AZURE_COSMOS_NOSQL_PROTECTION")]
        AZURE_COSMOS_NOSQL_PROTECTION,

        [EnumMember(Value = "AZURE_DEVOPS_ARTIFACTS_PROTECTION")]
        AZURE_DEVOPS_ARTIFACTS_PROTECTION,

        [EnumMember(Value = "AZURE_DEVOPS_DEVELOPER_COLLABORATION_PROTECTION")]
        AZURE_DEVOPS_DEVELOPER_COLLABORATION_PROTECTION,

        [EnumMember(Value = "AZURE_DEVOPS_PROTECTION")]
        AZURE_DEVOPS_PROTECTION,

        [EnumMember(Value = "AZURE_DEVOPS_REPOSITORY_PROTECTION")]
        AZURE_DEVOPS_REPOSITORY_PROTECTION,

        [EnumMember(Value = "AZURE_LAMINAR_OUTPOST_APPLICATION")]
        AZURE_LAMINAR_OUTPOST_APPLICATION,

        [EnumMember(Value = "AZURE_LAMINAR_OUTPOST_MANAGED_IDENTITY")]
        AZURE_LAMINAR_OUTPOST_MANAGED_IDENTITY,

        [EnumMember(Value = "AZURE_LAMINAR_TARGET_APPLICATION")]
        AZURE_LAMINAR_TARGET_APPLICATION,

        [EnumMember(Value = "AZURE_LAMINAR_TARGET_MANAGED_IDENTITY")]
        AZURE_LAMINAR_TARGET_MANAGED_IDENTITY,

        [EnumMember(Value = "AZURE_LOCAL_CLOUD_ACCOUNT")]
        AZURE_LOCAL_CLOUD_ACCOUNT,

        [EnumMember(Value = "AZURE_POSTGRES_FLEXIBLE_SERVER_PROTECTION")]
        AZURE_POSTGRES_FLEXIBLE_SERVER_PROTECTION,

        [EnumMember(Value = "AZURE_SQL_DB_PROTECTION")]
        AZURE_SQL_DB_PROTECTION,

        [EnumMember(Value = "AZURE_SQL_MI_PROTECTION")]
        AZURE_SQL_MI_PROTECTION,

        [EnumMember(Value = "CCES_BAAS")]
        CCES_BAAS,

        [EnumMember(Value = "CLOUDACCOUNTS")]
        CLOUDACCOUNTS,

        [EnumMember(Value = "CLOUD_COST_REPORT")]
        CLOUD_COST_REPORT,

        [EnumMember(Value = "CLOUD_DISCOVERY")]
        CLOUD_DISCOVERY,

        [EnumMember(Value = "CLOUD_NATIVE_ARCHIVAL")]
        CLOUD_NATIVE_ARCHIVAL,

        [EnumMember(Value = "CLOUD_NATIVE_ARCHIVAL_ENCRYPTION")]
        CLOUD_NATIVE_ARCHIVAL_ENCRYPTION,

        [EnumMember(Value = "CLOUD_NATIVE_BLOB_PROTECTION")]
        CLOUD_NATIVE_BLOB_PROTECTION,

        [EnumMember(Value = "CLOUD_NATIVE_CONFIG_PROTECTION")]
        CLOUD_NATIVE_CONFIG_PROTECTION,

        [EnumMember(Value = "CLOUD_NATIVE_DYNAMODB_PROTECTION")]
        CLOUD_NATIVE_DYNAMODB_PROTECTION,

        [EnumMember(Value = "CLOUD_NATIVE_PROTECTION")]
        CLOUD_NATIVE_PROTECTION,

        [EnumMember(Value = "CLOUD_NATIVE_S3_PROTECTION")]
        CLOUD_NATIVE_S3_PROTECTION,

        [EnumMember(Value = "CLOUD_NATIVE_UEM_KEY_MANAGEMENT")]
        CLOUD_NATIVE_UEM_KEY_MANAGEMENT,

        [EnumMember(Value = "CLOUD_SQL_PROTECTION")]
        CLOUD_SQL_PROTECTION,

        [EnumMember(Value = "CRITICAL_RESOURCE_PROTECTION")]
        CRITICAL_RESOURCE_PROTECTION,

        [EnumMember(Value = "CYBERRECOVERY_DATA_CLASSIFICATION_DATA")]
        CYBERRECOVERY_DATA_CLASSIFICATION_DATA,

        [EnumMember(Value = "CYBERRECOVERY_DATA_CLASSIFICATION_METADATA")]
        CYBERRECOVERY_DATA_CLASSIFICATION_METADATA,

        [EnumMember(Value = "DATA_CENTER_ROLE_BASED_ARCHIVAL")]
        DATA_CENTER_ROLE_BASED_ARCHIVAL,

        [EnumMember(Value = "DSPM_DATA")]
        DSPM_DATA,

        [EnumMember(Value = "DSPM_METADATA")]
        DSPM_METADATA,

        [EnumMember(Value = "EXOCOMPUTE")]
        EXOCOMPUTE,

        [EnumMember(Value = "FEATURE_UNSPECIFIED")]
        FEATURE_UNSPECIFIED,

        [EnumMember(Value = "GCP_BIGQUERY_PROTECTION")]
        GCP_BIGQUERY_PROTECTION,

        [EnumMember(Value = "GCP_BIGQUERY_RESERVATION")]
        GCP_BIGQUERY_RESERVATION,

        [EnumMember(Value = "GCP_GCS_PROTECTION")]
        GCP_GCS_PROTECTION,

        [EnumMember(Value = "GCP_SHARED_VPC_HOST")]
        GCP_SHARED_VPC_HOST,

        [EnumMember(Value = "GCP_SPANNER_PROTECTION")]
        GCP_SPANNER_PROTECTION,

        [EnumMember(Value = "GITHUB_ACTIONS_PROTECTION")]
        GITHUB_ACTIONS_PROTECTION,

        [EnumMember(Value = "GITHUB_DEVELOPER_COLLABORATION_PROTECTION")]
        GITHUB_DEVELOPER_COLLABORATION_PROTECTION,

        [EnumMember(Value = "GITHUB_PACKAGES_PROTECTION")]
        GITHUB_PACKAGES_PROTECTION,

        [EnumMember(Value = "GITHUB_REPOSITORY_PROTECTION")]
        GITHUB_REPOSITORY_PROTECTION,

        [EnumMember(Value = "GLUE_ICEBERG_PROTECTION")]
        GLUE_ICEBERG_PROTECTION,

        [EnumMember(Value = "KUBERNETES_PROTECTION")]
        KUBERNETES_PROTECTION,

        [EnumMember(Value = "LAMINAR_CROSS_ACCOUNT")]
        LAMINAR_CROSS_ACCOUNT,

        [EnumMember(Value = "LAMINAR_INTERNAL")]
        LAMINAR_INTERNAL,

        [EnumMember(Value = "LAMINAR_OUTPOST_APPLICATION")]
        LAMINAR_OUTPOST_APPLICATION,

        [EnumMember(Value = "LAMINAR_OUTPOST_MANAGED_IDENTITY")]
        LAMINAR_OUTPOST_MANAGED_IDENTITY,

        [EnumMember(Value = "LAMINAR_TARGET_APPLICATION")]
        LAMINAR_TARGET_APPLICATION,

        [EnumMember(Value = "LAMINAR_TARGET_MANAGED_IDENTITY")]
        LAMINAR_TARGET_MANAGED_IDENTITY,

        [EnumMember(Value = "OUTPOST")]
        OUTPOST,

        [EnumMember(Value = "RDS_PROTECTION")]
        RDS_PROTECTION,

        [EnumMember(Value = "ROLE_CHAINING")]
        ROLE_CHAINING,

        [EnumMember(Value = "S3_TABLES_ICEBERG_PROTECTION")]
        S3_TABLES_ICEBERG_PROTECTION,

        [EnumMember(Value = "SERVERS_AND_APPS")]
        SERVERS_AND_APPS


    } // enum CloudAccountFeature

} // namespace RubrikSecurityCloud.Types