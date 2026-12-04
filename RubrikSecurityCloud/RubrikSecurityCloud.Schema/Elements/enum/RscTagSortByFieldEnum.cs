// RscTagSortByFieldEnum.cs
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
    public enum RscTagSortByFieldEnum
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "KEY_VALUE")]
        KEY_VALUE,

        [EnumMember(Value = "LAST_MODIFIED")]
        LAST_MODIFIED,

        [EnumMember(Value = "NAME")]
        NAME


    } // enum RscTagSortByFieldEnum

} // namespace RubrikSecurityCloud.Types