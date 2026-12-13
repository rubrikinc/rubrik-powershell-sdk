// EntraIdConsentConditionKind.cs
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
    public enum EntraIdConsentConditionKind
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_CONSENT_CONDITION_KIND_EXCLUDE")]
        ENTRA_ID_CONSENT_CONDITION_KIND_EXCLUDE,

        [EnumMember(Value = "ENTRA_ID_CONSENT_CONDITION_KIND_INCLUDE")]
        ENTRA_ID_CONSENT_CONDITION_KIND_INCLUDE,

        [EnumMember(Value = "ENTRA_ID_CONSENT_CONDITION_KIND_UNSPECIFIED")]
        ENTRA_ID_CONSENT_CONDITION_KIND_UNSPECIFIED


    } // enum EntraIdConsentConditionKind

} // namespace RubrikSecurityCloud.Types