// PolicyEffect.cs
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
    public enum PolicyEffect
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_EFFECT_ALLOW")]
        POLICY_EFFECT_ALLOW,

        [EnumMember(Value = "POLICY_EFFECT_DENY")]
        POLICY_EFFECT_DENY,

        [EnumMember(Value = "POLICY_EFFECT_UNSPECIFIED")]
        POLICY_EFFECT_UNSPECIFIED


    } // enum PolicyEffect

} // namespace RubrikSecurityCloud.Types