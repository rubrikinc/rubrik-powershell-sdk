// OktaGroupSortByField.cs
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
    public enum OktaGroupSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GROUP_SORT_BY_NAME")]
        GROUP_SORT_BY_NAME,

        [EnumMember(Value = "GROUP_SORT_BY_TYPE")]
        GROUP_SORT_BY_TYPE,

        [EnumMember(Value = "GROUP_SORT_BY_UNSPECIFIED")]
        GROUP_SORT_BY_UNSPECIFIED


    } // enum OktaGroupSortByField

} // namespace RubrikSecurityCloud.Types