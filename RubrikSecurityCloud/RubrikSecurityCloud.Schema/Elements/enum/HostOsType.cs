// HostOsType.cs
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
    public enum HostOsType
    {
        [EnumMember(Value = "AIX")]
        AIX,

        [EnumMember(Value = "HPUX")]
        HPUX,

        [EnumMember(Value = "LINUX")]
        LINUX,

        [EnumMember(Value = "SOLARIS")]
        SOLARIS,

        [EnumMember(Value = "UNIX_LIKE")]
        UNIX_LIKE,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "WINDOWS")]
        WINDOWS


    } // enum HostOsType

} // namespace RubrikSecurityCloud.Types