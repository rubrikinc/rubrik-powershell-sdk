// OktaApplicationSortByField.cs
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
    public enum OktaApplicationSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "APPLICATION_SORT_BY_LABEL")]
        APPLICATION_SORT_BY_LABEL,

        [EnumMember(Value = "APPLICATION_SORT_BY_SIGN_ON_MODE")]
        APPLICATION_SORT_BY_SIGN_ON_MODE,

        [EnumMember(Value = "APPLICATION_SORT_BY_STATUS")]
        APPLICATION_SORT_BY_STATUS,

        [EnumMember(Value = "APPLICATION_SORT_BY_UNSPECIFIED")]
        APPLICATION_SORT_BY_UNSPECIFIED


    } // enum OktaApplicationSortByField

} // namespace RubrikSecurityCloud.Types