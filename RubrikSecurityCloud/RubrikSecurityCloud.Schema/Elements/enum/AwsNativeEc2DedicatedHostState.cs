// AwsNativeEc2DedicatedHostState.cs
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
    public enum AwsNativeEc2DedicatedHostState
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AVAILABLE")]
        AVAILABLE,

        [EnumMember(Value = "DEDICATED_HOST_STATE_UNSPECIFIED")]
        DEDICATED_HOST_STATE_UNSPECIFIED,

        [EnumMember(Value = "PENDING")]
        PENDING,

        [EnumMember(Value = "PERMANENT_FAILURE")]
        PERMANENT_FAILURE,

        [EnumMember(Value = "RELEASED")]
        RELEASED,

        [EnumMember(Value = "RELEASED_PERMANENT_FAILURE")]
        RELEASED_PERMANENT_FAILURE,

        [EnumMember(Value = "UNDER_ASSESSMENT")]
        UNDER_ASSESSMENT


    } // enum AwsNativeEc2DedicatedHostState

} // namespace RubrikSecurityCloud.Types