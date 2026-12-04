// OktaBehaviorDetectionStatus.cs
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
    public enum OktaBehaviorDetectionStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BEHAVIOR_DETECTION_STATUS_ACTIVE")]
        BEHAVIOR_DETECTION_STATUS_ACTIVE,

        [EnumMember(Value = "BEHAVIOR_DETECTION_STATUS_INACTIVE")]
        BEHAVIOR_DETECTION_STATUS_INACTIVE,

        [EnumMember(Value = "BEHAVIOR_DETECTION_STATUS_UNSPECIFIED")]
        BEHAVIOR_DETECTION_STATUS_UNSPECIFIED


    } // enum OktaBehaviorDetectionStatus

} // namespace RubrikSecurityCloud.Types