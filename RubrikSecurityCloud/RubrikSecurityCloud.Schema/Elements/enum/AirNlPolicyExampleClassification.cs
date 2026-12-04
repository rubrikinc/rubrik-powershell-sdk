// AirNlPolicyExampleClassification.cs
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
    public enum AirNlPolicyExampleClassification
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NL_POLICY_EXAMPLE_CLASSIFICATION_SAFE")]
        NL_POLICY_EXAMPLE_CLASSIFICATION_SAFE,

        [EnumMember(Value = "NL_POLICY_EXAMPLE_CLASSIFICATION_UNSPECIFIED")]
        NL_POLICY_EXAMPLE_CLASSIFICATION_UNSPECIFIED,

        [EnumMember(Value = "NL_POLICY_EXAMPLE_CLASSIFICATION_VIOLATES")]
        NL_POLICY_EXAMPLE_CLASSIFICATION_VIOLATES


    } // enum AirNlPolicyExampleClassification

} // namespace RubrikSecurityCloud.Types