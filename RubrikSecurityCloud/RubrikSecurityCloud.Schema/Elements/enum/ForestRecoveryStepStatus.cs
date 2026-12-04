// ForestRecoveryStepStatus.cs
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
    public enum ForestRecoveryStepStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_CANCELED")]
        FOREST_RECOVERY_STEP_STATUS_CANCELED,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_COMPLETED")]
        FOREST_RECOVERY_STEP_STATUS_COMPLETED,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_FAILED")]
        FOREST_RECOVERY_STEP_STATUS_FAILED,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_FAILURE_ACKNOWLEDGED")]
        FOREST_RECOVERY_STEP_STATUS_FAILURE_ACKNOWLEDGED,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_IN_PROGRESS")]
        FOREST_RECOVERY_STEP_STATUS_IN_PROGRESS,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_QUEUED")]
        FOREST_RECOVERY_STEP_STATUS_QUEUED,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_RESOLVE_NOW_TO_RESUME")]
        FOREST_RECOVERY_STEP_STATUS_RESOLVE_NOW_TO_RESUME,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_RETRYING")]
        FOREST_RECOVERY_STEP_STATUS_RETRYING,

        [EnumMember(Value = "FOREST_RECOVERY_STEP_STATUS_RETRY_FAILED")]
        FOREST_RECOVERY_STEP_STATUS_RETRY_FAILED


    } // enum ForestRecoveryStepStatus

} // namespace RubrikSecurityCloud.Types