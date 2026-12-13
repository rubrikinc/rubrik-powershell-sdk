// OktaAuthServerClaimValueType.cs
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
    public enum OktaAuthServerClaimValueType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_VALUE_TYPE_EXPRESSION")]
        AUTH_SERVER_CLAIM_VALUE_TYPE_EXPRESSION,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_VALUE_TYPE_GROUPS")]
        AUTH_SERVER_CLAIM_VALUE_TYPE_GROUPS,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_VALUE_TYPE_SYSTEM")]
        AUTH_SERVER_CLAIM_VALUE_TYPE_SYSTEM,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_VALUE_TYPE_UNSPECIFIED")]
        AUTH_SERVER_CLAIM_VALUE_TYPE_UNSPECIFIED


    } // enum OktaAuthServerClaimValueType

} // namespace RubrikSecurityCloud.Types