// GcpSpannerDatabaseDialect.cs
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
    public enum GcpSpannerDatabaseDialect
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GOOGLE_STANDARD_SQL")]
        GOOGLE_STANDARD_SQL,

        [EnumMember(Value = "POSTGRESQL")]
        POSTGRESQL


    } // enum GcpSpannerDatabaseDialect

} // namespace RubrikSecurityCloud.Types