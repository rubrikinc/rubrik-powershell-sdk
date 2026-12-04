// ForestRecoveryJobPhase.cs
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
    public enum ForestRecoveryJobPhase
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_COMPLETED")]
        FOREST_RECOVERY_JOB_PHASE_COMPLETED,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_HEALTH_CHECKS")]
        FOREST_RECOVERY_JOB_PHASE_HEALTH_CHECKS,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_HEALTH_CHECK_RETRY")]
        FOREST_RECOVERY_JOB_PHASE_HEALTH_CHECK_RETRY,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_PRE_PROMOTION")]
        FOREST_RECOVERY_JOB_PHASE_PRE_PROMOTION,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_PRE_RECOVERY")]
        FOREST_RECOVERY_JOB_PHASE_PRE_RECOVERY,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_PROMOTION")]
        FOREST_RECOVERY_JOB_PHASE_PROMOTION,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_QUEUED")]
        FOREST_RECOVERY_JOB_PHASE_QUEUED,

        [EnumMember(Value = "FOREST_RECOVERY_JOB_PHASE_RECOVERY")]
        FOREST_RECOVERY_JOB_PHASE_RECOVERY


    } // enum ForestRecoveryJobPhase

} // namespace RubrikSecurityCloud.Types