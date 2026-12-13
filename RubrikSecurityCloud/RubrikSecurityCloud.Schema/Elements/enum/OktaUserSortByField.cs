// OktaUserSortByField.cs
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
    public enum OktaUserSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "USER_SORT_BY_DISPLAY_NAME")]
        USER_SORT_BY_DISPLAY_NAME,

        [EnumMember(Value = "USER_SORT_BY_STATUS")]
        USER_SORT_BY_STATUS,

        [EnumMember(Value = "USER_SORT_BY_UNSPECIFIED")]
        USER_SORT_BY_UNSPECIFIED


    } // enum OktaUserSortByField

} // namespace RubrikSecurityCloud.Types