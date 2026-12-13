// MaintenanceModeType.cs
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
    public enum MaintenanceModeType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MAINTENANCE_MODE_TYPE_SEQUENTIAL")]
        MAINTENANCE_MODE_TYPE_SEQUENTIAL,

        [EnumMember(Value = "MAINTENANCE_MODE_TYPE_SINGLE")]
        MAINTENANCE_MODE_TYPE_SINGLE,

        [EnumMember(Value = "MAINTENANCE_MODE_TYPE_UNSPECIFIED")]
        MAINTENANCE_MODE_TYPE_UNSPECIFIED


    } // enum MaintenanceModeType

} // namespace RubrikSecurityCloud.Types