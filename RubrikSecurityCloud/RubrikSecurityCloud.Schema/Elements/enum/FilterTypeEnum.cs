// FilterTypeEnum.cs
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
    public enum FilterTypeEnum
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ADVANCED_FILTER")]
        ADVANCED_FILTER,

        [EnumMember(Value = "AD_FOREST_NAME")]
        AD_FOREST_NAME,

        [EnumMember(Value = "ANOMALY_DATE_RANGE")]
        ANOMALY_DATE_RANGE,

        [EnumMember(Value = "ARCHIVAL_LOCATION")]
        ARCHIVAL_LOCATION,

        [EnumMember(Value = "AUDIT_OBJECT_TYPE")]
        AUDIT_OBJECT_TYPE,

        [EnumMember(Value = "BLAST_RADIUS_DATA_TYPE")]
        BLAST_RADIUS_DATA_TYPE,

        [EnumMember(Value = "BLAST_RADIUS_OBJECT")]
        BLAST_RADIUS_OBJECT,

        [EnumMember(Value = "CDM_ROLE")]
        CDM_ROLE,

        [EnumMember(Value = "CLOUD_ACCOUNT")]
        CLOUD_ACCOUNT,

        [EnumMember(Value = "CLOUD_COST_ACCOUNT_FILTER")]
        CLOUD_COST_ACCOUNT_FILTER,

        [EnumMember(Value = "CLOUD_COST_RESOURCE_GROUP_FILTER")]
        CLOUD_COST_RESOURCE_GROUP_FILTER,

        [EnumMember(Value = "CLUSTER_FILTER")]
        CLUSTER_FILTER,

        [EnumMember(Value = "DATE_RANGE")]
        DATE_RANGE,

        [EnumMember(Value = "DATE_SELECT")]
        DATE_SELECT,

        [EnumMember(Value = "EVENT_OBJECT_TYPE")]
        EVENT_OBJECT_TYPE,

        [EnumMember(Value = "EVENT_TYPE")]
        EVENT_TYPE,

        [EnumMember(Value = "GROUP_MEMBERSHIP_MEMBER")]
        GROUP_MEMBERSHIP_MEMBER,

        [EnumMember(Value = "GROUP_MEMBERSHIP_MEMBER_DOMAIN")]
        GROUP_MEMBERSHIP_MEMBER_DOMAIN,

        [EnumMember(Value = "GROUP_MEMBERSHIP_MEMBER_OF")]
        GROUP_MEMBERSHIP_MEMBER_OF,

        [EnumMember(Value = "GROUP_MEMBERSHIP_MEMBER_OF_DOMAIN")]
        GROUP_MEMBERSHIP_MEMBER_OF_DOMAIN,

        [EnumMember(Value = "IDENTITY_ACTIVITY_ACTION")]
        IDENTITY_ACTIVITY_ACTION,

        [EnumMember(Value = "IDENTITY_ACTIVITY_ACTOR")]
        IDENTITY_ACTIVITY_ACTOR,

        [EnumMember(Value = "IDENTITY_ACTIVITY_ACTOR_IP_ADDRESS")]
        IDENTITY_ACTIVITY_ACTOR_IP_ADDRESS,

        [EnumMember(Value = "IDENTITY_ACTIVITY_CHANGED_ATTRIBUTE")]
        IDENTITY_ACTIVITY_CHANGED_ATTRIBUTE,

        [EnumMember(Value = "IDENTITY_ACTIVITY_SOURCE")]
        IDENTITY_ACTIVITY_SOURCE,

        [EnumMember(Value = "IDENTITY_ACTIVITY_SOURCE_DC")]
        IDENTITY_ACTIVITY_SOURCE_DC,

        [EnumMember(Value = "IDENTITY_ACTIVITY_TARGET")]
        IDENTITY_ACTIVITY_TARGET,

        [EnumMember(Value = "IDENTITY_ACTIVITY_TARGET_ENTITY_TYPE")]
        IDENTITY_ACTIVITY_TARGET_ENTITY_TYPE,

        [EnumMember(Value = "IDENTITY_INVENTORY_DATA_TYPE")]
        IDENTITY_INVENTORY_DATA_TYPE,

        [EnumMember(Value = "IDENTITY_INVENTORY_DEPARTMENT")]
        IDENTITY_INVENTORY_DEPARTMENT,

        [EnumMember(Value = "IDENTITY_INVENTORY_SOURCE")]
        IDENTITY_INVENTORY_SOURCE,

        [EnumMember(Value = "IDENTITY_RISK_SOURCE_DC")]
        IDENTITY_RISK_SOURCE_DC,

        [EnumMember(Value = "INSTANCE")]
        INSTANCE,

        [EnumMember(Value = "MULTI_SELECT")]
        MULTI_SELECT,

        [EnumMember(Value = "NODE_FILTER")]
        NODE_FILTER,

        [EnumMember(Value = "OBJECT_FID")]
        OBJECT_FID,

        [EnumMember(Value = "OBJECT_LOCATION")]
        OBJECT_LOCATION,

        [EnumMember(Value = "ORGANIZATION")]
        ORGANIZATION,

        [EnumMember(Value = "PAUSED_OBJECT_TYPE")]
        PAUSED_OBJECT_TYPE,

        [EnumMember(Value = "POLICY_ID")]
        POLICY_ID,

        [EnumMember(Value = "RESOURCE_GROUP_FILTER")]
        RESOURCE_GROUP_FILTER,

        [EnumMember(Value = "ROLE")]
        ROLE,

        [EnumMember(Value = "SEARCH")]
        SEARCH,

        [EnumMember(Value = "SIGNIN_LOGS_APPLICATION")]
        SIGNIN_LOGS_APPLICATION,

        [EnumMember(Value = "SIGNIN_LOGS_AUTHENTICATION_METHOD")]
        SIGNIN_LOGS_AUTHENTICATION_METHOD,

        [EnumMember(Value = "SIGNIN_LOGS_DEVICE_NAME")]
        SIGNIN_LOGS_DEVICE_NAME,

        [EnumMember(Value = "SIGNIN_LOGS_DISPLAY_NAME")]
        SIGNIN_LOGS_DISPLAY_NAME,

        [EnumMember(Value = "SIGNIN_LOGS_ERROR_CODE")]
        SIGNIN_LOGS_ERROR_CODE,

        [EnumMember(Value = "SIGNIN_LOGS_EVENT_ID")]
        SIGNIN_LOGS_EVENT_ID,

        [EnumMember(Value = "SIGNIN_LOGS_IP_ADDRESS")]
        SIGNIN_LOGS_IP_ADDRESS,

        [EnumMember(Value = "SIGNIN_LOGS_LOCATION")]
        SIGNIN_LOGS_LOCATION,

        [EnumMember(Value = "SIGNIN_LOGS_LOGON_TYPE")]
        SIGNIN_LOGS_LOGON_TYPE,

        [EnumMember(Value = "SIGNIN_LOGS_MFA_STATUS")]
        SIGNIN_LOGS_MFA_STATUS,

        [EnumMember(Value = "SIGNIN_LOGS_PROCESS_NAME")]
        SIGNIN_LOGS_PROCESS_NAME,

        [EnumMember(Value = "SIGNIN_LOGS_RESOURCE_NAME")]
        SIGNIN_LOGS_RESOURCE_NAME,

        [EnumMember(Value = "SIGNIN_LOGS_TENANT")]
        SIGNIN_LOGS_TENANT,

        [EnumMember(Value = "SIGNIN_LOGS_USER_ID")]
        SIGNIN_LOGS_USER_ID,

        [EnumMember(Value = "SIGNIN_LOGS_USER_SID")]
        SIGNIN_LOGS_USER_SID,

        [EnumMember(Value = "SINGLE_SELECT")]
        SINGLE_SELECT,

        [EnumMember(Value = "SLA_COMPLIANCE_RANGE")]
        SLA_COMPLIANCE_RANGE,

        [EnumMember(Value = "SLA_DOMAIN")]
        SLA_DOMAIN,

        [EnumMember(Value = "SSO_GROUP_FILTER")]
        SSO_GROUP_FILTER,

        [EnumMember(Value = "SYSTEM_TAG_FILTER")]
        SYSTEM_TAG_FILTER,

        [EnumMember(Value = "UNRECOGNIZED")]
        UNRECOGNIZED,

        [EnumMember(Value = "USER")]
        USER


    } // enum FilterTypeEnum

} // namespace RubrikSecurityCloud.Types