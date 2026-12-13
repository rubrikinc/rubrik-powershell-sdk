// OktaNetworkZoneType.cs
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
    public enum OktaNetworkZoneType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DYNAMIC")]
        DYNAMIC,

        [EnumMember(Value = "DYNAMIC_V2")]
        DYNAMIC_V2,

        [EnumMember(Value = "IP")]
        IP,

        [EnumMember(Value = "NETWORK_ZONE_TYPE_UNSPECIFIED")]
        NETWORK_ZONE_TYPE_UNSPECIFIED


    } // enum OktaNetworkZoneType

} // namespace RubrikSecurityCloud.Types