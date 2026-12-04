// OktaAuthenticatorStatus.cs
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
    public enum OktaAuthenticatorStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTHENTICATOR_STATUS_ACTIVE")]
        AUTHENTICATOR_STATUS_ACTIVE,

        [EnumMember(Value = "AUTHENTICATOR_STATUS_INACTIVE")]
        AUTHENTICATOR_STATUS_INACTIVE,

        [EnumMember(Value = "AUTHENTICATOR_STATUS_UNSPECIFIED")]
        AUTHENTICATOR_STATUS_UNSPECIFIED


    } // enum OktaAuthenticatorStatus

} // namespace RubrikSecurityCloud.Types