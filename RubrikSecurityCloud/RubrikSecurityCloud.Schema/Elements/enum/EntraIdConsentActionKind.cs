// EntraIdConsentActionKind.cs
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
    public enum EntraIdConsentActionKind
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_CONSENT_ACTION_KIND_FOR_ALL")]
        ENTRA_ID_CONSENT_ACTION_KIND_FOR_ALL,

        [EnumMember(Value = "ENTRA_ID_CONSENT_ACTION_KIND_OWNED_RESOURCE")]
        ENTRA_ID_CONSENT_ACTION_KIND_OWNED_RESOURCE,

        [EnumMember(Value = "ENTRA_ID_CONSENT_ACTION_KIND_SELF")]
        ENTRA_ID_CONSENT_ACTION_KIND_SELF,

        [EnumMember(Value = "ENTRA_ID_CONSENT_ACTION_KIND_UNSPECIFIED")]
        ENTRA_ID_CONSENT_ACTION_KIND_UNSPECIFIED


    } // enum EntraIdConsentActionKind

} // namespace RubrikSecurityCloud.Types