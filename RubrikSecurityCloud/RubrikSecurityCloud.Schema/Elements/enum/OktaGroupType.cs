// OktaGroupType.cs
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
    public enum OktaGroupType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "APP_GROUP")]
        APP_GROUP,

        [EnumMember(Value = "BUILT_IN")]
        BUILT_IN,

        [EnumMember(Value = "GROUP_TYPE_UNSPECIFIED")]
        GROUP_TYPE_UNSPECIFIED,

        [EnumMember(Value = "OKTA_GROUP")]
        OKTA_GROUP


    } // enum OktaGroupType

} // namespace RubrikSecurityCloud.Types