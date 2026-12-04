// GetRcvRegionsFilterField.cs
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
    public enum GetRcvRegionsFilterField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BUNDLE")]
        BUNDLE,

        [EnumMember(Value = "LOCATION_TYPE")]
        LOCATION_TYPE,

        [EnumMember(Value = "REDUNDANCY")]
        REDUNDANCY,

        [EnumMember(Value = "TIER")]
        TIER


    } // enum GetRcvRegionsFilterField

} // namespace RubrikSecurityCloud.Types