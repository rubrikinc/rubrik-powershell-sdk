// OktaProfileMappingDirection.cs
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
    public enum OktaProfileMappingDirection
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_DIRECTION_TO_OKTA")]
        OKTA_PROFILE_MAPPING_DIRECTION_TO_OKTA,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_DIRECTION_TO_SOURCE_OBJECT")]
        OKTA_PROFILE_MAPPING_DIRECTION_TO_SOURCE_OBJECT,

        [EnumMember(Value = "OKTA_PROFILE_MAPPING_DIRECTION_UNSPECIFIED")]
        OKTA_PROFILE_MAPPING_DIRECTION_UNSPECIFIED


    } // enum OktaProfileMappingDirection

} // namespace RubrikSecurityCloud.Types