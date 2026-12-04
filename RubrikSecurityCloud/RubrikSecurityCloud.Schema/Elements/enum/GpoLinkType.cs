// GpoLinkType.cs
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
    public enum GpoLinkType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DOMAIN")]
        DOMAIN,

        [EnumMember(Value = "ORGANIZATIONAL_UNIT")]
        ORGANIZATIONAL_UNIT,

        [EnumMember(Value = "UNKNOWN_TYPE")]
        UNKNOWN_TYPE


    } // enum GpoLinkType

} // namespace RubrikSecurityCloud.Types