// OktaAuthServerScopeConsent.cs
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
    public enum OktaAuthServerScopeConsent
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTH_SERVER_SCOPE_CONSENT_FLEXIBLE")]
        AUTH_SERVER_SCOPE_CONSENT_FLEXIBLE,

        [EnumMember(Value = "AUTH_SERVER_SCOPE_CONSENT_IMPLICIT")]
        AUTH_SERVER_SCOPE_CONSENT_IMPLICIT,

        [EnumMember(Value = "AUTH_SERVER_SCOPE_CONSENT_REQUIRED")]
        AUTH_SERVER_SCOPE_CONSENT_REQUIRED,

        [EnumMember(Value = "AUTH_SERVER_SCOPE_CONSENT_UNSPECIFIED")]
        AUTH_SERVER_SCOPE_CONSENT_UNSPECIFIED


    } // enum OktaAuthServerScopeConsent

} // namespace RubrikSecurityCloud.Types