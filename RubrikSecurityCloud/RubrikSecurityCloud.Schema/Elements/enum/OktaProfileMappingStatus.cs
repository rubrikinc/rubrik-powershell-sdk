// OktaProfileMappingStatus.cs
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
    public enum OktaProfileMappingStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_STATUS_ABSENT")]
        OKTA_PROFILE_MAPPING_STATUS_ABSENT,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_STATUS_PRESENT")]
        OKTA_PROFILE_MAPPING_STATUS_PRESENT,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_STATUS_UNSPECIFIED")]
        OKTA_PROFILE_MAPPING_STATUS_UNSPECIFIED


    } // enum OktaProfileMappingStatus

} // namespace RubrikSecurityCloud.Types