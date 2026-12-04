// DeviceType.cs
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
    public enum DeviceType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DESKTOP")]
        DESKTOP,

        [EnumMember(Value = "DEVICE_UNKNOWN")]
        DEVICE_UNKNOWN,

        [EnumMember(Value = "DEVICE_UNSPECIFIED")]
        DEVICE_UNSPECIFIED,

        [EnumMember(Value = "MOBILE")]
        MOBILE,

        [EnumMember(Value = "TABLET")]
        TABLET


    } // enum DeviceType

} // namespace RubrikSecurityCloud.Types