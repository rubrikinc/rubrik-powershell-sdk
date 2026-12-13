// OktaGroupPushMappingSortByField.cs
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
    public enum OktaGroupPushMappingSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GROUP_PUSH_MAPPING_SORT_BY_LAST_UPDATED")]
        GROUP_PUSH_MAPPING_SORT_BY_LAST_UPDATED,

        [EnumMember(Value = "GROUP_PUSH_MAPPING_SORT_BY_OKTA_GROUP_NAME")]
        GROUP_PUSH_MAPPING_SORT_BY_OKTA_GROUP_NAME,

        [EnumMember(Value = "GROUP_PUSH_MAPPING_SORT_BY_STATUS")]
        GROUP_PUSH_MAPPING_SORT_BY_STATUS,

        [EnumMember(Value = "GROUP_PUSH_MAPPING_SORT_BY_UNSPECIFIED")]
        GROUP_PUSH_MAPPING_SORT_BY_UNSPECIFIED


    } // enum OktaGroupPushMappingSortByField

} // namespace RubrikSecurityCloud.Types