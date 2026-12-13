// OktaRecoveryType.cs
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
    public enum OktaRecoveryType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "RECOVERY_TYPE_UNSPECIFIED")]
        RECOVERY_TYPE_UNSPECIFIED,

        [EnumMember(Value = "RECOVER_SELECTED_ONLY")]
        RECOVER_SELECTED_ONLY,

        [EnumMember(Value = "RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS")]
        RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS,

        [EnumMember(Value = "RECOVER_SELECTED_WITH_RELATIONSHIPS")]
        RECOVER_SELECTED_WITH_RELATIONSHIPS


    } // enum OktaRecoveryType

} // namespace RubrikSecurityCloud.Types