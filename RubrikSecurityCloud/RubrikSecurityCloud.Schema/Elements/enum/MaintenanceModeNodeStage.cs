// MaintenanceModeNodeStage.cs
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
    public enum MaintenanceModeNodeStage
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NODE_STAGE_ENTERING_MAINTENANCE")]
        NODE_STAGE_ENTERING_MAINTENANCE,

        [EnumMember(Value = "NODE_STAGE_EXITING_MAINTENANCE")]
        NODE_STAGE_EXITING_MAINTENANCE,

        [EnumMember(Value = "NODE_STAGE_IN_MAINTENANCE")]
        NODE_STAGE_IN_MAINTENANCE,

        [EnumMember(Value = "NODE_STAGE_PRECHECKS")]
        NODE_STAGE_PRECHECKS,

        [EnumMember(Value = "NODE_STAGE_QUIESCING")]
        NODE_STAGE_QUIESCING,

        [EnumMember(Value = "NODE_STAGE_RESTARTING_SERVICES")]
        NODE_STAGE_RESTARTING_SERVICES,

        [EnumMember(Value = "NODE_STAGE_UNDOING")]
        NODE_STAGE_UNDOING,

        [EnumMember(Value = "NODE_STAGE_UNSPECIFIED")]
        NODE_STAGE_UNSPECIFIED,

        [EnumMember(Value = "NODE_STAGE_VERIFYING_NODE")]
        NODE_STAGE_VERIFYING_NODE


    } // enum MaintenanceModeNodeStage

} // namespace RubrikSecurityCloud.Types