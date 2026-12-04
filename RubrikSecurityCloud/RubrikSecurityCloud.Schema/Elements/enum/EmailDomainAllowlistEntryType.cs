// EmailDomainAllowlistEntryType.cs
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
    public enum EmailDomainAllowlistEntryType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_DOMAIN")]
        EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_DOMAIN,

        [EnumMember(Value = "EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_EMAIL")]
        EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_EMAIL,

        [EnumMember(Value = "EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_UNSPECIFIED")]
        EMAIL_DOMAIN_ALLOWLIST_ENTRY_TYPE_UNSPECIFIED


    } // enum EmailDomainAllowlistEntryType

} // namespace RubrikSecurityCloud.Types