// SlaProtectionStatus.cs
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
    public enum SlaProtectionStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SLA_PROTECTION_STATUS_DO_NOT_PROTECT")]
        SLA_PROTECTION_STATUS_DO_NOT_PROTECT,

        [EnumMember(Value = "SLA_PROTECTION_STATUS_NO_SLA")]
        SLA_PROTECTION_STATUS_NO_SLA,

        [EnumMember(Value = "SLA_PROTECTION_STATUS_PROTECTED")]
        SLA_PROTECTION_STATUS_PROTECTED


    } // enum SlaProtectionStatus

} // namespace RubrikSecurityCloud.Types