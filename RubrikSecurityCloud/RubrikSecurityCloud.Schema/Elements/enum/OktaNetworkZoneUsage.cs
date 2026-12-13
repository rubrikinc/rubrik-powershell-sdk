// OktaNetworkZoneUsage.cs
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
    public enum OktaNetworkZoneUsage
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BLOCKLIST_USAGE")]
        BLOCKLIST_USAGE,

        [EnumMember(Value = "NETWORK_ZONE_USAGE_UNSPECIFIED")]
        NETWORK_ZONE_USAGE_UNSPECIFIED,

        [EnumMember(Value = "POLICY_USAGE")]
        POLICY_USAGE


    } // enum OktaNetworkZoneUsage

} // namespace RubrikSecurityCloud.Types