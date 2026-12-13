// OktaObjectType.cs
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
    public enum OktaObjectType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ADMIN_ROLE")]
        ADMIN_ROLE,

        [EnumMember(Value = "ADMIN_ROLE_ASSIGNMENT")]
        ADMIN_ROLE_ASSIGNMENT,

        [EnumMember(Value = "APPLICATION")]
        APPLICATION,

        [EnumMember(Value = "APPLICATION_CLAIM")]
        APPLICATION_CLAIM,

        [EnumMember(Value = "APPLICATION_GRANT")]
        APPLICATION_GRANT,

        [EnumMember(Value = "APPLICATION_SCHEMA")]
        APPLICATION_SCHEMA,

        [EnumMember(Value = "AUTHENTICATOR")]
        AUTHENTICATOR,

        [EnumMember(Value = "AUTH_SERVER")]
        AUTH_SERVER,

        [EnumMember(Value = "AUTH_SERVER_CLAIM")]
        AUTH_SERVER_CLAIM,

        [EnumMember(Value = "AUTH_SERVER_POLICY")]
        AUTH_SERVER_POLICY,

        [EnumMember(Value = "AUTH_SERVER_POLICY_RULE")]
        AUTH_SERVER_POLICY_RULE,

        [EnumMember(Value = "AUTH_SERVER_SCOPE")]
        AUTH_SERVER_SCOPE,

        [EnumMember(Value = "BEHAVIOR_DETECTION")]
        BEHAVIOR_DETECTION,

        [EnumMember(Value = "DEVICE_ASSURANCE_POLICY")]
        DEVICE_ASSURANCE_POLICY,

        [EnumMember(Value = "EVENT_HOOK")]
        EVENT_HOOK,

        [EnumMember(Value = "GENERAL_SECURITY_SETTING")]
        GENERAL_SECURITY_SETTING,

        [EnumMember(Value = "GROUP")]
        GROUP,

        [EnumMember(Value = "GROUP_PUSH_MAPPING")]
        GROUP_PUSH_MAPPING,

        [EnumMember(Value = "GROUP_RULE")]
        GROUP_RULE,

        [EnumMember(Value = "GROUP_SCHEMA")]
        GROUP_SCHEMA,

        [EnumMember(Value = "IDENTITY_PROVIDER")]
        IDENTITY_PROVIDER,

        [EnumMember(Value = "IDP_KEY_CREDENTIAL")]
        IDP_KEY_CREDENTIAL,

        [EnumMember(Value = "INLINE_HOOK")]
        INLINE_HOOK,

        [EnumMember(Value = "NETWORK_ZONE")]
        NETWORK_ZONE,

        [EnumMember(Value = "POLICY")]
        POLICY,

        [EnumMember(Value = "POLICY_RULE")]
        POLICY_RULE,

        [EnumMember(Value = "PROFILE_MAPPING")]
        PROFILE_MAPPING,

        [EnumMember(Value = "PROVISIONING_SETTING")]
        PROVISIONING_SETTING,

        [EnumMember(Value = "RESOURCE_SET")]
        RESOURCE_SET,

        [EnumMember(Value = "UNSPECIFIED")]
        UNSPECIFIED,

        [EnumMember(Value = "USER")]
        USER,

        [EnumMember(Value = "USERS_OF_GROUP")]
        USERS_OF_GROUP,

        [EnumMember(Value = "USER_SCHEMA")]
        USER_SCHEMA,

        [EnumMember(Value = "USER_TYPE")]
        USER_TYPE,

        [EnumMember(Value = "WORKFLOW")]
        WORKFLOW,

        [EnumMember(Value = "WORKFLOW_DATA_TABLE")]
        WORKFLOW_DATA_TABLE


    } // enum OktaObjectType

} // namespace RubrikSecurityCloud.Types