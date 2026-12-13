// OktaPolicyStatus.cs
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
    public enum OktaPolicyStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_STATUS_ACTIVE")]
        POLICY_STATUS_ACTIVE,

        [EnumMember(Value = "POLICY_STATUS_INACTIVE")]
        POLICY_STATUS_INACTIVE,

        [EnumMember(Value = "POLICY_STATUS_UNSPECIFIED")]
        POLICY_STATUS_UNSPECIFIED


    } // enum OktaPolicyStatus

} // namespace RubrikSecurityCloud.Types