// ActiveDirectorySnapshotComparisonPhase.cs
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
    public enum ActiveDirectorySnapshotComparisonPhase
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_SNAPSHOT_COMPARISON_PHASE_UNSPECIFIED")]
        ACTIVE_DIRECTORY_SNAPSHOT_COMPARISON_PHASE_UNSPECIFIED,

        [EnumMember(Value = "DRIFT_JOB")]
        DRIFT_JOB,

        [EnumMember(Value = "POST_DRIFT_JOB")]
        POST_DRIFT_JOB,

        [EnumMember(Value = "PREPARING_SNAPSHOTS")]
        PREPARING_SNAPSHOTS


    } // enum ActiveDirectorySnapshotComparisonPhase

} // namespace RubrikSecurityCloud.Types