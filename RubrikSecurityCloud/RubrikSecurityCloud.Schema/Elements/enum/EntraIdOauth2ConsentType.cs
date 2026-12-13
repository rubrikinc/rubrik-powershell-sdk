// EntraIdOauth2ConsentType.cs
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
    public enum EntraIdOauth2ConsentType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_OAUTH2_CONSENT_TYPE_ALL_PRINCIPALS")]
        ENTRA_ID_OAUTH2_CONSENT_TYPE_ALL_PRINCIPALS,

        [EnumMember(Value = "ENTRA_ID_OAUTH2_CONSENT_TYPE_PRINCIPAL")]
        ENTRA_ID_OAUTH2_CONSENT_TYPE_PRINCIPAL,

        [EnumMember(Value = "ENTRA_ID_OAUTH2_CONSENT_TYPE_UNSPECIFIED")]
        ENTRA_ID_OAUTH2_CONSENT_TYPE_UNSPECIFIED


    } // enum EntraIdOauth2ConsentType

} // namespace RubrikSecurityCloud.Types