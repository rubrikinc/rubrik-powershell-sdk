// IntuneObjectType.cs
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
    public enum IntuneObjectType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_APP_CONFIGURATION_POLICY")]
        INTUNE_OBJECT_TYPE_APP_CONFIGURATION_POLICY,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_APP_PROTECTION_POLICY")]
        INTUNE_OBJECT_TYPE_APP_PROTECTION_POLICY,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ASSIGNMENT")]
        INTUNE_OBJECT_TYPE_ASSIGNMENT,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ASSIGNMENT_FILTER")]
        INTUNE_OBJECT_TYPE_ASSIGNMENT_FILTER,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_AUTOPILOT_PROFILE")]
        INTUNE_OBJECT_TYPE_AUTOPILOT_PROFILE,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_COMPLIANCE_POLICY")]
        INTUNE_OBJECT_TYPE_COMPLIANCE_POLICY,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_CONFIGURATION_PROFILE")]
        INTUNE_OBJECT_TYPE_CONFIGURATION_PROFILE,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ENDPOINT_SECURITY_POLICY")]
        INTUNE_OBJECT_TYPE_ENDPOINT_SECURITY_POLICY,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ENROLLMENT_CONFIGURATION")]
        INTUNE_OBJECT_TYPE_ENROLLMENT_CONFIGURATION,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_GROUP_POLICY_CONFIGURATION")]
        INTUNE_OBJECT_TYPE_GROUP_POLICY_CONFIGURATION,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_HARDWARE_CONFIGURATION")]
        INTUNE_OBJECT_TYPE_HARDWARE_CONFIGURATION,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_MANAGED_DEVICE")]
        INTUNE_OBJECT_TYPE_MANAGED_DEVICE,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_MOBILE_APP")]
        INTUNE_OBJECT_TYPE_MOBILE_APP,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_NOTIFICATION_TEMPLATE")]
        INTUNE_OBJECT_TYPE_NOTIFICATION_TEMPLATE,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_OTHER")]
        INTUNE_OBJECT_TYPE_OTHER,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_REUSABLE_SETTING")]
        INTUNE_OBJECT_TYPE_REUSABLE_SETTING,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ROLE_ASSIGNMENT")]
        INTUNE_OBJECT_TYPE_ROLE_ASSIGNMENT,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_ROLE_DEFINITION")]
        INTUNE_OBJECT_TYPE_ROLE_DEFINITION,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_SCOPE_TAG")]
        INTUNE_OBJECT_TYPE_SCOPE_TAG,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_SCRIPT")]
        INTUNE_OBJECT_TYPE_SCRIPT,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_SETTINGS_CATALOG_POLICY")]
        INTUNE_OBJECT_TYPE_SETTINGS_CATALOG_POLICY,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_TERMS_AND_CONDITIONS")]
        INTUNE_OBJECT_TYPE_TERMS_AND_CONDITIONS,

        [EnumMember(Value = "INTUNE_OBJECT_TYPE_UNSPECIFIED")]
        INTUNE_OBJECT_TYPE_UNSPECIFIED


    } // enum IntuneObjectType

} // namespace RubrikSecurityCloud.Types