// OktaAuthServerClaimType.cs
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
    public enum OktaAuthServerClaimType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_TYPE_IDENTITY")]
        AUTH_SERVER_CLAIM_TYPE_IDENTITY,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_TYPE_RESOURCE")]
        AUTH_SERVER_CLAIM_TYPE_RESOURCE,

        [EnumMember(Value = "AUTH_SERVER_CLAIM_TYPE_UNSPECIFIED")]
        AUTH_SERVER_CLAIM_TYPE_UNSPECIFIED


    } // enum OktaAuthServerClaimType

} // namespace RubrikSecurityCloud.Types