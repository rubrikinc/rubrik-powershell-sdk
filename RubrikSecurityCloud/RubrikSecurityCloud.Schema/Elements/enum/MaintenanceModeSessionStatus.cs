// MaintenanceModeSessionStatus.cs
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
    public enum MaintenanceModeSessionStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_CANCELLED")]
        MAINTENANCE_MODE_SESSION_STATUS_CANCELLED,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_COMPLETED")]
        MAINTENANCE_MODE_SESSION_STATUS_COMPLETED,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_FAILED")]
        MAINTENANCE_MODE_SESSION_STATUS_FAILED,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_NONE")]
        MAINTENANCE_MODE_SESSION_STATUS_NONE,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_PAUSED")]
        MAINTENANCE_MODE_SESSION_STATUS_PAUSED,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_RUNNING")]
        MAINTENANCE_MODE_SESSION_STATUS_RUNNING,

        [EnumMember(Value = "MAINTENANCE_MODE_SESSION_STATUS_SCHEDULED")]
        MAINTENANCE_MODE_SESSION_STATUS_SCHEDULED


    } // enum MaintenanceModeSessionStatus

} // namespace RubrikSecurityCloud.Types