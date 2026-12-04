// PolicyOperator.cs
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
    public enum PolicyOperator
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_OPERATOR_IN")]
        POLICY_OPERATOR_IN,

        [EnumMember(Value = "POLICY_OPERATOR_UNSPECIFIED")]
        POLICY_OPERATOR_UNSPECIFIED


    } // enum PolicyOperator

} // namespace RubrikSecurityCloud.Types