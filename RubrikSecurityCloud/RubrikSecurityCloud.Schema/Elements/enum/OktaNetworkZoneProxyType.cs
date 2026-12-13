// OktaNetworkZoneProxyType.cs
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
    public enum OktaNetworkZoneProxyType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ANY")]
        ANY,

        [EnumMember(Value = "ANY_PROXY")]
        ANY_PROXY,

        [EnumMember(Value = "NETWORK_ZONE_PROXY_TYPE_UNSPECIFIED")]
        NETWORK_ZONE_PROXY_TYPE_UNSPECIFIED,

        [EnumMember(Value = "NOT_ANONYMIZER")]
        NOT_ANONYMIZER,

        [EnumMember(Value = "TOR_ANONYMIZER")]
        TOR_ANONYMIZER


    } // enum OktaNetworkZoneProxyType

} // namespace RubrikSecurityCloud.Types