// ForestRestoreJobPhase.cs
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
    public enum ForestRestoreJobPhase
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CDM_JOBS_QUEUED")]
        CDM_JOBS_QUEUED,

        [EnumMember(Value = "COMPLETED")]
        COMPLETED,

        [EnumMember(Value = "HEALTH_CHECKS")]
        HEALTH_CHECKS,

        [EnumMember(Value = "HEALTH_CHECK_RETRY")]
        HEALTH_CHECK_RETRY,

        [EnumMember(Value = "HOST_PROMOTION")]
        HOST_PROMOTION,

        [EnumMember(Value = "HOST_PROMOTION_JOBS_QUEUED")]
        HOST_PROMOTION_JOBS_QUEUED,

        [EnumMember(Value = "JOB_PHASE_UNSPECIFIED")]
        JOB_PHASE_UNSPECIFIED,

        [EnumMember(Value = "OTHER_DCS_RECOVERY")]
        OTHER_DCS_RECOVERY,

        [EnumMember(Value = "ROOT_DC_RECOVERY")]
        ROOT_DC_RECOVERY,

        [EnumMember(Value = "SNAPSHOT_DOWNLOAD")]
        SNAPSHOT_DOWNLOAD,

        [EnumMember(Value = "START_CDM_JOBS")]
        START_CDM_JOBS


    } // enum ForestRestoreJobPhase

} // namespace RubrikSecurityCloud.Types