// OktaNetworkZoneListMode.cs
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
    public enum OktaNetworkZoneListMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NETWORK_ZONE_LIST_MODE_EXCLUDE")]
        NETWORK_ZONE_LIST_MODE_EXCLUDE,

        [EnumMember(Value = "NETWORK_ZONE_LIST_MODE_INCLUDE")]
        NETWORK_ZONE_LIST_MODE_INCLUDE,

        [EnumMember(Value = "NETWORK_ZONE_LIST_MODE_NOT_CONFIGURED")]
        NETWORK_ZONE_LIST_MODE_NOT_CONFIGURED,

        [EnumMember(Value = "NETWORK_ZONE_LIST_MODE_UNSPECIFIED")]
        NETWORK_ZONE_LIST_MODE_UNSPECIFIED


    } // enum OktaNetworkZoneListMode

} // namespace RubrikSecurityCloud.Types