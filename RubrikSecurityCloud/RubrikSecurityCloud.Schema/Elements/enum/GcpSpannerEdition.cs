// GcpSpannerEdition.cs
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
    public enum GcpSpannerEdition
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SPANNER_ENTERPRISE")]
        SPANNER_ENTERPRISE,

        [EnumMember(Value = "SPANNER_ENTERPRISE_PLUS")]
        SPANNER_ENTERPRISE_PLUS,

        [EnumMember(Value = "SPANNER_STANDARD")]
        SPANNER_STANDARD


    } // enum GcpSpannerEdition

} // namespace RubrikSecurityCloud.Types