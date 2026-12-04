// GcpBucketLocationType.cs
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
    public enum GcpBucketLocationType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CONFIGURABLE_DUAL_REGION")]
        CONFIGURABLE_DUAL_REGION,

        [EnumMember(Value = "MULTI_REGION")]
        MULTI_REGION,

        [EnumMember(Value = "PREDEFINED_DUAL_REGION")]
        PREDEFINED_DUAL_REGION,

        [EnumMember(Value = "SINGLE_REGION")]
        SINGLE_REGION


    } // enum GcpBucketLocationType

} // namespace RubrikSecurityCloud.Types