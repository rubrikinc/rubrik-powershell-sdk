// OktaProfileMappingPushStatus.cs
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
    public enum OktaProfileMappingPushStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_PUSH_STATUS_DONT_PUSH")]
        OKTA_PROFILE_MAPPING_PUSH_STATUS_DONT_PUSH,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_PUSH_STATUS_PUSH")]
        OKTA_PROFILE_MAPPING_PUSH_STATUS_PUSH,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_PUSH_STATUS_UNSPECIFIED")]
        OKTA_PROFILE_MAPPING_PUSH_STATUS_UNSPECIFIED


    } // enum OktaProfileMappingPushStatus

} // namespace RubrikSecurityCloud.Types