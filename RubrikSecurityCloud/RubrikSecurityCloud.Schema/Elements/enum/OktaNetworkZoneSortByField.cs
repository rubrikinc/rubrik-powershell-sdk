// OktaNetworkZoneSortByField.cs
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
    public enum OktaNetworkZoneSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NETWORK_ZONE_SORT_BY_NAME")]
        NETWORK_ZONE_SORT_BY_NAME,

        [EnumMember(Value = "NETWORK_ZONE_SORT_BY_STATUS")]
        NETWORK_ZONE_SORT_BY_STATUS,

        [EnumMember(Value = "NETWORK_ZONE_SORT_BY_UNSPECIFIED")]
        NETWORK_ZONE_SORT_BY_UNSPECIFIED


    } // enum OktaNetworkZoneSortByField

} // namespace RubrikSecurityCloud.Types