// OktaBehaviorDetectionLocationGranularity.cs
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
    public enum OktaBehaviorDetectionLocationGranularity
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BEHAVIOR_DETECTION_LOCATION_GRANULARITY_CITY")]
        BEHAVIOR_DETECTION_LOCATION_GRANULARITY_CITY,

        [EnumMember(Value = "BEHAVIOR_DETECTION_LOCATION_GRANULARITY_COUNTRY")]
        BEHAVIOR_DETECTION_LOCATION_GRANULARITY_COUNTRY,

        [EnumMember(Value = "BEHAVIOR_DETECTION_LOCATION_GRANULARITY_LAT_LONG")]
        BEHAVIOR_DETECTION_LOCATION_GRANULARITY_LAT_LONG,

        [EnumMember(Value = "BEHAVIOR_DETECTION_LOCATION_GRANULARITY_SUBDIVISION")]
        BEHAVIOR_DETECTION_LOCATION_GRANULARITY_SUBDIVISION,

        [EnumMember(Value = "BEHAVIOR_DETECTION_LOCATION_GRANULARITY_UNSPECIFIED")]
        BEHAVIOR_DETECTION_LOCATION_GRANULARITY_UNSPECIFIED


    } // enum OktaBehaviorDetectionLocationGranularity

} // namespace RubrikSecurityCloud.Types