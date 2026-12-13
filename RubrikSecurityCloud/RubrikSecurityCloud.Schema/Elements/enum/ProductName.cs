// ProductName.cs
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
    public enum ProductName
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AAD")]
        AAD,

        [EnumMember(Value = "AAD_B2B_RECOVERY")]
        AAD_B2B_RECOVERY,

        [EnumMember(Value = "AAD_CYBER_POSTURE")]
        AAD_CYBER_POSTURE,

        [EnumMember(Value = "AAD_CYBER_RECOVERY")]
        AAD_CYBER_RECOVERY,

        [EnumMember(Value = "ANNAPURNA")]
        ANNAPURNA,

        [EnumMember(Value = "APPFLOWS")]
        APPFLOWS,

        [EnumMember(Value = "APPFLOWS_ADFR")]
        APPFLOWS_ADFR,

        [EnumMember(Value = "APPFLOWS_UCL")]
        APPFLOWS_UCL,

        [EnumMember(Value = "ATLASSIAN_CONFLUENCE")]
        ATLASSIAN_CONFLUENCE,

        [EnumMember(Value = "ATLASSIAN_JIRA")]
        ATLASSIAN_JIRA,

        [EnumMember(Value = "AWS_BAAS")]
        AWS_BAAS,

        [EnumMember(Value = "AWS_BAAS_STORAGE")]
        AWS_BAAS_STORAGE,

        [EnumMember(Value = "BAAS_UNSTRUCTURED")]
        BAAS_UNSTRUCTURED,

        [EnumMember(Value = "CC_ES")]
        CC_ES,

        [EnumMember(Value = "CLOUDNATIVE")]
        CLOUDNATIVE,

        [EnumMember(Value = "CLOUD_APPLICATION_RESILIENCE")]
        CLOUD_APPLICATION_RESILIENCE,

        [EnumMember(Value = "CLOUD_UNSTRUCTURED")]
        CLOUD_UNSTRUCTURED,

        [EnumMember(Value = "CODEBASE_RECOVERY")]
        CODEBASE_RECOVERY,

        [EnumMember(Value = "DSPM_CLOUD")]
        DSPM_CLOUD,

        [EnumMember(Value = "DSPM_O365")]
        DSPM_O365,

        [EnumMember(Value = "DYNAMICS_365")]
        DYNAMICS_365,

        [EnumMember(Value = "EDGE")]
        EDGE,

        [EnumMember(Value = "GOOGLE_WORKSPACE")]
        GOOGLE_WORKSPACE,

        [EnumMember(Value = "GPS")]
        GPS,

        [EnumMember(Value = "KUBERNETES")]
        KUBERNETES,

        [EnumMember(Value = "LAMINAR")]
        LAMINAR,

        [EnumMember(Value = "LAMINAR_LITE_UCL")]
        LAMINAR_LITE_UCL,

        [EnumMember(Value = "M365_BACKUP_STORAGE")]
        M365_BACKUP_STORAGE,

        [EnumMember(Value = "NASCD_BAAS")]
        NASCD_BAAS,

        [EnumMember(Value = "NAS_CLOUDDIRECT")]
        NAS_CLOUDDIRECT,

        [EnumMember(Value = "NOSQL")]
        NOSQL,

        [EnumMember(Value = "O365")]
        O365,

        [EnumMember(Value = "OKTA")]
        OKTA,

        [EnumMember(Value = "OKTA_CIAM")]
        OKTA_CIAM,

        [EnumMember(Value = "OKTA_CYBER_POSTURE")]
        OKTA_CYBER_POSTURE,

        [EnumMember(Value = "ONPREM_AD")]
        ONPREM_AD,

        [EnumMember(Value = "ONPREM_AD_CP")]
        ONPREM_AD_CP,

        [EnumMember(Value = "ONPREM_AD_CR")]
        ONPREM_AD_CR,

        [EnumMember(Value = "POWER_PLATFORM")]
        POWER_PLATFORM,

        [EnumMember(Value = "RADAR")]
        RADAR,

        [EnumMember(Value = "RADAR_BAAS")]
        RADAR_BAAS,

        [EnumMember(Value = "RADAR_BAAS_UNSTRUCTURED")]
        RADAR_BAAS_UNSTRUCTURED,

        [EnumMember(Value = "RADAR_CLU")]
        RADAR_CLU,

        [EnumMember(Value = "RADAR_CLU_INVESTIGATION")]
        RADAR_CLU_INVESTIGATION,

        [EnumMember(Value = "RADAR_INVESTIGATION")]
        RADAR_INVESTIGATION,

        [EnumMember(Value = "RADAR_NAS")]
        RADAR_NAS,

        [EnumMember(Value = "RADAR_NAS_INVESTIGATION")]
        RADAR_NAS_INVESTIGATION,

        [EnumMember(Value = "RADAR_O365")]
        RADAR_O365,

        [EnumMember(Value = "RADAR_O365_INVESTIGATION")]
        RADAR_O365_INVESTIGATION,

        [EnumMember(Value = "RADAR_UCL")]
        RADAR_UCL,

        [EnumMember(Value = "RADAR_UCL_INVESTIGATION")]
        RADAR_UCL_INVESTIGATION,

        [EnumMember(Value = "RCV")]
        RCV,

        [EnumMember(Value = "RCV_UCL")]
        RCV_UCL,

        [EnumMember(Value = "RDP")]
        RDP,

        [EnumMember(Value = "RUBRIK_AGENT_CLOUD")]
        RUBRIK_AGENT_CLOUD,

        [EnumMember(Value = "RVC_LOCAL_STORAGE")]
        RVC_LOCAL_STORAGE,

        [EnumMember(Value = "RVC_SHARED_STORAGE")]
        RVC_SHARED_STORAGE,

        [EnumMember(Value = "SALESFORCE")]
        SALESFORCE,

        [EnumMember(Value = "SALESFORCE_ARCHIVAL")]
        SALESFORCE_ARCHIVAL,

        [EnumMember(Value = "SALESFORCE_DEVOPS_ADD_ON")]
        SALESFORCE_DEVOPS_ADD_ON,

        [EnumMember(Value = "SAPHANA")]
        SAPHANA,

        [EnumMember(Value = "SENSITIVE_DATA_MONITORING_CLOUD_UNSTRUCTURED")]
        SENSITIVE_DATA_MONITORING_CLOUD_UNSTRUCTURED,

        [EnumMember(Value = "SONAR")]
        SONAR,

        [EnumMember(Value = "SONAR_BAAS")]
        SONAR_BAAS,

        [EnumMember(Value = "SONAR_NAS")]
        SONAR_NAS,

        [EnumMember(Value = "SONAR_O365")]
        SONAR_O365,

        [EnumMember(Value = "SONAR_UCL")]
        SONAR_UCL,

        [EnumMember(Value = "TH_BAAS")]
        TH_BAAS,

        [EnumMember(Value = "TH_BAAS_UNSTRUCTURED")]
        TH_BAAS_UNSTRUCTURED,

        [EnumMember(Value = "TM_BAAS")]
        TM_BAAS,

        [EnumMember(Value = "TM_BAAS_UNSTRUCTURED")]
        TM_BAAS_UNSTRUCTURED,

        [EnumMember(Value = "UNSPECIFIED_NAME")]
        UNSPECIFIED_NAME,

        [EnumMember(Value = "USER_ACCESS")]
        USER_ACCESS,

        [EnumMember(Value = "USER_INTELLIGENCE")]
        USER_INTELLIGENCE


    } // enum ProductName

} // namespace RubrikSecurityCloud.Types