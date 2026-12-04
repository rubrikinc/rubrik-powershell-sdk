// IdentityAlertEventType.cs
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
    public enum IdentityAlertEventType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EVENT_TYPE_AUTHENTICATION")]
        EVENT_TYPE_AUTHENTICATION,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_ACL_CHANGE")]
        EVENT_TYPE_IDENTITY_ACL_CHANGE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_ADD")]
        EVENT_TYPE_IDENTITY_ADD,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_APP_ROLE_ASSIGNMENT_ADD")]
        EVENT_TYPE_IDENTITY_APP_ROLE_ASSIGNMENT_ADD,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_APP_ROLE_ASSIGNMENT_REMOVE")]
        EVENT_TYPE_IDENTITY_APP_ROLE_ASSIGNMENT_REMOVE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_ATTRIBUTE_CHANGE")]
        EVENT_TYPE_IDENTITY_ATTRIBUTE_CHANGE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_BASELINE")]
        EVENT_TYPE_IDENTITY_BASELINE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_DELETE")]
        EVENT_TYPE_IDENTITY_DELETE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_GPO_ADD")]
        EVENT_TYPE_IDENTITY_GPO_ADD,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_GPO_CHANGE")]
        EVENT_TYPE_IDENTITY_GPO_CHANGE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_GPO_DELETE")]
        EVENT_TYPE_IDENTITY_GPO_DELETE,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_MEMBERSHIP_ADD")]
        EVENT_TYPE_IDENTITY_MEMBERSHIP_ADD,

        [EnumMember(Value = "EVENT_TYPE_IDENTITY_MEMBERSHIP_REMOVE")]
        EVENT_TYPE_IDENTITY_MEMBERSHIP_REMOVE,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_ASSIGNMENT_ADD")]
        EVENT_TYPE_INTUNE_ASSIGNMENT_ADD,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_ASSIGNMENT_CHANGE")]
        EVENT_TYPE_INTUNE_ASSIGNMENT_CHANGE,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_ASSIGNMENT_REMOVE")]
        EVENT_TYPE_INTUNE_ASSIGNMENT_REMOVE,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_DEVICE_ACTION")]
        EVENT_TYPE_INTUNE_DEVICE_ACTION,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_OBJECT_ADD")]
        EVENT_TYPE_INTUNE_OBJECT_ADD,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_OBJECT_CHANGE")]
        EVENT_TYPE_INTUNE_OBJECT_CHANGE,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_OBJECT_DELETE")]
        EVENT_TYPE_INTUNE_OBJECT_DELETE,

        [EnumMember(Value = "EVENT_TYPE_INTUNE_OTHER")]
        EVENT_TYPE_INTUNE_OTHER,

        [EnumMember(Value = "EVENT_TYPE_UNSPECIFIED")]
        EVENT_TYPE_UNSPECIFIED


    } // enum IdentityAlertEventType

} // namespace RubrikSecurityCloud.Types