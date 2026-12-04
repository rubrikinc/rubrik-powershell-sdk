// ProviderTypeV2.cs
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
    public enum ProviderTypeV2
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CROWDSTRIKE_NG_SIEM")]
        CROWDSTRIKE_NG_SIEM,

        [EnumMember(Value = "CUSTOM")]
        CUSTOM,

        [EnumMember(Value = "GOOGLE_SECOPS")]
        GOOGLE_SECOPS,

        [EnumMember(Value = "LOGSCALE")]
        LOGSCALE,

        [EnumMember(Value = "MICROSOFT_SENTINEL")]
        MICROSOFT_SENTINEL,

        [EnumMember(Value = "PAGERDUTY")]
        PAGERDUTY,

        [EnumMember(Value = "PROVIDER_TYPE_UNSPECIFIED")]
        PROVIDER_TYPE_UNSPECIFIED,

        [EnumMember(Value = "SPLUNK")]
        SPLUNK


    } // enum ProviderTypeV2

} // namespace RubrikSecurityCloud.Types