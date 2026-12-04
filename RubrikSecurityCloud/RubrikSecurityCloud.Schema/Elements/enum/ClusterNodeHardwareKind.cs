// ClusterNodeHardwareKind.cs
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
    public enum ClusterNodeHardwareKind
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "RUBRIK_APPLIANCE")]
        RUBRIK_APPLIANCE,

        [EnumMember(Value = "THIRD_PARTY")]
        THIRD_PARTY


    } // enum ClusterNodeHardwareKind

} // namespace RubrikSecurityCloud.Types