// M365ConfigWorkload.cs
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
    public enum M365ConfigWorkload
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DEFENDER")]
        DEFENDER,

        [EnumMember(Value = "EXCHANGE")]
        EXCHANGE,

        [EnumMember(Value = "ONEDRIVE")]
        ONEDRIVE,

        [EnumMember(Value = "PURVIEW")]
        PURVIEW,

        [EnumMember(Value = "SHAREPOINT")]
        SHAREPOINT,

        [EnumMember(Value = "TEAMS")]
        TEAMS


    } // enum M365ConfigWorkload

} // namespace RubrikSecurityCloud.Types