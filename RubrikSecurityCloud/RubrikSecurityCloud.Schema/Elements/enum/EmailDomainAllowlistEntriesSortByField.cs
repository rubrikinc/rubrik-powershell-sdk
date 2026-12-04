// EmailDomainAllowlistEntriesSortByField.cs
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
    public enum EmailDomainAllowlistEntriesSortByField
    {
        [EnumMember(Value = "CREATED_AT")]
        CREATED_AT,

        [EnumMember(Value = "ENTRY_TYPE")]
        ENTRY_TYPE,

        [EnumMember(Value = "ENTRY_VALUE")]
        ENTRY_VALUE,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN


    } // enum EmailDomainAllowlistEntriesSortByField

} // namespace RubrikSecurityCloud.Types