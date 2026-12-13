// OktaNetworkZoneStatus.cs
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
    public enum OktaNetworkZoneStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NETWORK_ZONE_ACTIVE")]
        NETWORK_ZONE_ACTIVE,

        [EnumMember(Value = "NETWORK_ZONE_INACTIVE")]
        NETWORK_ZONE_INACTIVE,

        [EnumMember(Value = "NETWORK_ZONE_STATUS_UNSPECIFIED")]
        NETWORK_ZONE_STATUS_UNSPECIFIED


    } // enum OktaNetworkZoneStatus

} // namespace RubrikSecurityCloud.Types