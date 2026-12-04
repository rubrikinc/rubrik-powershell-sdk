// IrPrerequisiteCheckStatus.cs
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
    public enum IrPrerequisiteCheckStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "IR_PREREQUISITE_CHECK_STATUS_HEALTHY")]
        IR_PREREQUISITE_CHECK_STATUS_HEALTHY,

        [EnumMember(Value = "IR_PREREQUISITE_CHECK_STATUS_NEEDS_ATTENTION")]
        IR_PREREQUISITE_CHECK_STATUS_NEEDS_ATTENTION,

        [EnumMember(Value = "IR_PREREQUISITE_CHECK_STATUS_NOT_CONFIGURED")]
        IR_PREREQUISITE_CHECK_STATUS_NOT_CONFIGURED,

        [EnumMember(Value = "IR_PREREQUISITE_CHECK_STATUS_UNKNOWN")]
        IR_PREREQUISITE_CHECK_STATUS_UNKNOWN


    } // enum IrPrerequisiteCheckStatus

} // namespace RubrikSecurityCloud.Types