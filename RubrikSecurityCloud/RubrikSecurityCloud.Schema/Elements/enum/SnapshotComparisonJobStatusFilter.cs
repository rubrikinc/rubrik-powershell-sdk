// SnapshotComparisonJobStatusFilter.cs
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
    public enum SnapshotComparisonJobStatusFilter
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "COMPLETED")]
        COMPLETED,

        [EnumMember(Value = "FAILED")]
        FAILED,

        [EnumMember(Value = "IN_PROGRESS")]
        IN_PROGRESS,

        [EnumMember(Value = "SNAPSHOT_COMPARISON_JOB_STATUS_FILTER_UNSPECIFIED")]
        SNAPSHOT_COMPARISON_JOB_STATUS_FILTER_UNSPECIFIED


    } // enum SnapshotComparisonJobStatusFilter

} // namespace RubrikSecurityCloud.Types