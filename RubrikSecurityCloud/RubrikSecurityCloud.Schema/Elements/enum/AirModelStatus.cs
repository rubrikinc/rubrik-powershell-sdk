// AirModelStatus.cs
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
    public enum AirModelStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MODEL_STATUS_AUTHORIZED")]
        MODEL_STATUS_AUTHORIZED,

        [EnumMember(Value = "MODEL_STATUS_NONE")]
        MODEL_STATUS_NONE,

        [EnumMember(Value = "MODEL_STATUS_UNAUTHORIZED")]
        MODEL_STATUS_UNAUTHORIZED,

        [EnumMember(Value = "MODEL_STATUS_UNSPECIFIED")]
        MODEL_STATUS_UNSPECIFIED


    } // enum AirModelStatus

} // namespace RubrikSecurityCloud.Types