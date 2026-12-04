// RscTagFilterField.cs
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
    public enum RscTagFilterField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "KEY_VALUE")]
        KEY_VALUE,

        [EnumMember(Value = "LAST_MODIFIED")]
        LAST_MODIFIED,

        [EnumMember(Value = "NAME")]
        NAME,

        [EnumMember(Value = "NATIVE_TAG_SOURCE")]
        NATIVE_TAG_SOURCE,

        [EnumMember(Value = "SLA_DOMAIN_ID")]
        SLA_DOMAIN_ID


    } // enum RscTagFilterField

} // namespace RubrikSecurityCloud.Types