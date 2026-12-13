// PolarisReportViewType.cs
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
    public enum PolarisReportViewType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACCOUNT_LIFECYCLE_REPORT")]
        ACCOUNT_LIFECYCLE_REPORT,

        [EnumMember(Value = "ACCOUNT_LOCKOUTS_REPORT")]
        ACCOUNT_LOCKOUTS_REPORT,

        [EnumMember(Value = "ACTIVE_DIRECTORY_FOREST_RECOVERY_REPORT")]
        ACTIVE_DIRECTORY_FOREST_RECOVERY_REPORT,

        [EnumMember(Value = "ALLOWED_HITS_REPORT")]
        ALLOWED_HITS_REPORT,

        [EnumMember(Value = "ANOMALY_DETECTION_COMPLIANCE_REPORT")]
        ANOMALY_DETECTION_COMPLIANCE_REPORT,

        [EnumMember(Value = "ANOMALY_REPORT")]
        ANOMALY_REPORT,

        [EnumMember(Value = "AUDIT_REPORT")]
        AUDIT_REPORT,

        [EnumMember(Value = "BACKUP_STRIKES_REPORT")]
        BACKUP_STRIKES_REPORT,

        [EnumMember(Value = "BLAST_RADIUS_REPORT")]
        BLAST_RADIUS_REPORT,

        [EnumMember(Value = "CDM_USER_REPORT")]
        CDM_USER_REPORT,

        [EnumMember(Value = "CLOUD_COMPLIANCE_REPORT")]
        CLOUD_COMPLIANCE_REPORT,

        [EnumMember(Value = "CLOUD_COST_REPORT")]
        CLOUD_COST_REPORT,

        [EnumMember(Value = "CLOUD_OVERLAP_OBJECTS_REPORT")]
        CLOUD_OVERLAP_OBJECTS_REPORT,

        [EnumMember(Value = "CNP_OBJECT_CAPACITY_OVER_TIME_REPORT")]
        CNP_OBJECT_CAPACITY_OVER_TIME_REPORT,

        [EnumMember(Value = "CNP_OBJECT_CAPACITY_REPORT")]
        CNP_OBJECT_CAPACITY_REPORT,

        [EnumMember(Value = "CNP_PROTECTION_TASKS_DETAIL_REPORT")]
        CNP_PROTECTION_TASKS_DETAIL_REPORT,

        [EnumMember(Value = "CNP_RECOVERY_TASKS_DETAIL_REPORT")]
        CNP_RECOVERY_TASKS_DETAIL_REPORT,

        [EnumMember(Value = "COMPLIANCE_REPORT")]
        COMPLIANCE_REPORT,

        [EnumMember(Value = "CONSOLIDATED_LICENSE_USAGE_REPORT")]
        CONSOLIDATED_LICENSE_USAGE_REPORT,

        [EnumMember(Value = "DISK_STATUS_REPORT")]
        DISK_STATUS_REPORT,

        [EnumMember(Value = "DNS_ACTIVITY_REPORT")]
        DNS_ACTIVITY_REPORT,

        [EnumMember(Value = "EVENTS_REPORT")]
        EVENTS_REPORT,

        [EnumMember(Value = "FAILOVER_REPORT")]
        FAILOVER_REPORT,

        [EnumMember(Value = "GPO_CAP_CHANGES_REPORT")]
        GPO_CAP_CHANGES_REPORT,

        [EnumMember(Value = "GROUP_CHANGES_REPORT")]
        GROUP_CHANGES_REPORT,

        [EnumMember(Value = "GROUP_MEMBERSHIP_REPORT")]
        GROUP_MEMBERSHIP_REPORT,

        [EnumMember(Value = "IDENTITY_ACTIVITY_REPORT")]
        IDENTITY_ACTIVITY_REPORT,

        [EnumMember(Value = "IDENTITY_INVENTORY_REPORT")]
        IDENTITY_INVENTORY_REPORT,

        [EnumMember(Value = "IDENTITY_RISKS_REPORT")]
        IDENTITY_RISKS_REPORT,

        [EnumMember(Value = "IDENTITY_SEGMENTATION_AUDIT_REPORT")]
        IDENTITY_SEGMENTATION_AUDIT_REPORT,

        [EnumMember(Value = "INDEXING_REPORT")]
        INDEXING_REPORT,

        [EnumMember(Value = "INFRASTRUCTURE_REPORT")]
        INFRASTRUCTURE_REPORT,

        [EnumMember(Value = "LICENSE_USAGE_REPORT")]
        LICENSE_USAGE_REPORT,

        [EnumMember(Value = "LOG_TASKS_REPORT")]
        LOG_TASKS_REPORT,

        [EnumMember(Value = "OBJECT_AUDIT_REPORT")]
        OBJECT_AUDIT_REPORT,

        [EnumMember(Value = "OBJECT_BACKUP_TASK_SUMMARY_REPORT")]
        OBJECT_BACKUP_TASK_SUMMARY_REPORT,

        [EnumMember(Value = "OBJECT_CAPACITY_BY_ARCHIVAL_LOCATION_REPORT")]
        OBJECT_CAPACITY_BY_ARCHIVAL_LOCATION_REPORT,

        [EnumMember(Value = "OBJECT_CAPACITY_OVERTIME_REPORT")]
        OBJECT_CAPACITY_OVERTIME_REPORT,

        [EnumMember(Value = "OBJECT_CAPACITY_REPORT")]
        OBJECT_CAPACITY_REPORT,

        [EnumMember(Value = "PASSWORD_CHANGE_HISTORY_REPORT")]
        PASSWORD_CHANGE_HISTORY_REPORT,

        [EnumMember(Value = "PAUSED_CLUSTERS_REPORT")]
        PAUSED_CLUSTERS_REPORT,

        [EnumMember(Value = "PAUSED_OBJECTS_REPORT")]
        PAUSED_OBJECTS_REPORT,

        [EnumMember(Value = "PAUSED_SLA_REPORT")]
        PAUSED_SLA_REPORT,

        [EnumMember(Value = "PRIVILEGED_IDENTITY_REPORT")]
        PRIVILEGED_IDENTITY_REPORT,

        [EnumMember(Value = "PROTECTION_REPORT")]
        PROTECTION_REPORT,

        [EnumMember(Value = "PROTECTION_TASKS_DETAIL_REPORT")]
        PROTECTION_TASKS_DETAIL_REPORT,

        [EnumMember(Value = "QAUTH_OBJECTS_REPORT")]
        QAUTH_OBJECTS_REPORT,

        [EnumMember(Value = "QAUTH_ROLES_REPORT")]
        QAUTH_ROLES_REPORT,

        [EnumMember(Value = "RADAR_REPORT")]
        RADAR_REPORT,

        [EnumMember(Value = "RECOVERY_TASKS_DETAIL_REPORT")]
        RECOVERY_TASKS_DETAIL_REPORT,

        [EnumMember(Value = "REPORT_UNSPECIFIED")]
        REPORT_UNSPECIFIED,

        [EnumMember(Value = "ROLE_REPORT")]
        ROLE_REPORT,

        [EnumMember(Value = "RUBRIK_AI_REPORT")]
        RUBRIK_AI_REPORT,

        [EnumMember(Value = "SERVICE_ACCOUNT_REPORT")]
        SERVICE_ACCOUNT_REPORT,

        [EnumMember(Value = "SIGNIN_LOGS_REPORT")]
        SIGNIN_LOGS_REPORT,

        [EnumMember(Value = "SLA_AUDIT_REPORT")]
        SLA_AUDIT_REPORT,

        [EnumMember(Value = "SONAR_CONTENT")]
        SONAR_CONTENT,

        [EnumMember(Value = "SONAR_REPORT")]
        SONAR_REPORT,

        [EnumMember(Value = "SSO_GROUP_REPORT")]
        SSO_GROUP_REPORT,

        [EnumMember(Value = "TASK_SUMMARY_REPORT")]
        TASK_SUMMARY_REPORT,

        [EnumMember(Value = "THREAT_MONITORING_COMPLIANCE_REPORT")]
        THREAT_MONITORING_COMPLIANCE_REPORT,

        [EnumMember(Value = "THREAT_MONITORING_REPORT")]
        THREAT_MONITORING_REPORT,

        [EnumMember(Value = "THREAT_MONITORING_THREAT_DETECTION_REPORT")]
        THREAT_MONITORING_THREAT_DETECTION_REPORT,

        [EnumMember(Value = "USER_REPORT")]
        USER_REPORT,

        [EnumMember(Value = "VSPHERE_VM_EXCLUDED_DISKS_REPORT")]
        VSPHERE_VM_EXCLUDED_DISKS_REPORT


    } // enum PolarisReportViewType

} // namespace RubrikSecurityCloud.Types