// OktaNetworkZoneFilterInclusionRule.cs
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
    public enum OktaNetworkZoneFilterInclusionRule
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_NETWORK_ZONE_EXCLUDED")]
        OKTA_NETWORK_ZONE_EXCLUDED,

        [EnumMember(Value = "OKTA_NETWORK_ZONE_INCLUDED")]
        OKTA_NETWORK_ZONE_INCLUDED,

        [EnumMember(Value = "OKTA_NETWORK_ZONE_INCLUSION_RULE_UNSPECIFIED")]
        OKTA_NETWORK_ZONE_INCLUSION_RULE_UNSPECIFIED


    } // enum OktaNetworkZoneFilterInclusionRule

} // namespace RubrikSecurityCloud.Types