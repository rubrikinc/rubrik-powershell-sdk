// GpoDataAvailability.cs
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
    public enum GpoDataAvailability
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GPO_DATA_AVAILABILITY_UNSPECIFIED")]
        GPO_DATA_AVAILABILITY_UNSPECIFIED,

        [EnumMember(Value = "GPO_DATA_AVAILABLE")]
        GPO_DATA_AVAILABLE,

        [EnumMember(Value = "GPO_DATA_CLUSTER_UNAVAILABLE")]
        GPO_DATA_CLUSTER_UNAVAILABLE,

        [EnumMember(Value = "GPO_DATA_SNAPSHOT_EXPIRED")]
        GPO_DATA_SNAPSHOT_EXPIRED


    } // enum GpoDataAvailability

} // namespace RubrikSecurityCloud.Types