// OktaStagedUserRecoveryStrategy.cs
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
    public enum OktaStagedUserRecoveryStrategy
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "FULL_STATE_REVERSION")]
        FULL_STATE_REVERSION,

        [EnumMember(Value = "SMART_RESTORE")]
        SMART_RESTORE,

        [EnumMember(Value = "STAGED_USER_RECOVERY_STRATEGY_UNSPECIFIED")]
        STAGED_USER_RECOVERY_STRATEGY_UNSPECIFIED


    } // enum OktaStagedUserRecoveryStrategy

} // namespace RubrikSecurityCloud.Types