// OktaBehaviorDetectionType.cs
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
    public enum OktaBehaviorDetectionType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_ANOMALOUS_DEVICE")]
        BEHAVIOR_DETECTION_TYPE_ANOMALOUS_DEVICE,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_ANOMALOUS_IP")]
        BEHAVIOR_DETECTION_TYPE_ANOMALOUS_IP,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_ANOMALOUS_LOCATION")]
        BEHAVIOR_DETECTION_TYPE_ANOMALOUS_LOCATION,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_NEW_ASN")]
        BEHAVIOR_DETECTION_TYPE_NEW_ASN,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_UNSPECIFIED")]
        BEHAVIOR_DETECTION_TYPE_UNSPECIFIED,

        [EnumMember(Value = "BEHAVIOR_DETECTION_TYPE_VELOCITY")]
        BEHAVIOR_DETECTION_TYPE_VELOCITY


    } // enum OktaBehaviorDetectionType

} // namespace RubrikSecurityCloud.Types