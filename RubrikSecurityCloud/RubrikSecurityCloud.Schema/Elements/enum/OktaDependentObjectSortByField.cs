// OktaDependentObjectSortByField.cs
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
    public enum OktaDependentObjectSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DEPENDENT_OBJECT_SORT_BY_NAME")]
        DEPENDENT_OBJECT_SORT_BY_NAME,

        [EnumMember(Value = "DEPENDENT_OBJECT_SORT_BY_TYPE")]
        DEPENDENT_OBJECT_SORT_BY_TYPE,

        [EnumMember(Value = "DEPENDENT_OBJECT_SORT_BY_UNSPECIFIED")]
        DEPENDENT_OBJECT_SORT_BY_UNSPECIFIED


    } // enum OktaDependentObjectSortByField

} // namespace RubrikSecurityCloud.Types