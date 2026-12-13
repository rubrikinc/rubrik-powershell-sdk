// OktaPasswordResetStrategy.cs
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
    public enum OktaPasswordResetStrategy
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTOMATICALLY_GENERATE")]
        AUTOMATICALLY_GENERATE,

        [EnumMember(Value = "MANUALLY_ENTER")]
        MANUALLY_ENTER,

        [EnumMember(Value = "PASSWORD_RESET_STRATEGY_UNSPECIFIED")]
        PASSWORD_RESET_STRATEGY_UNSPECIFIED,

        [EnumMember(Value = "TRIGGER_PASSWORD_RESET_EMAIL")]
        TRIGGER_PASSWORD_RESET_EMAIL


    } // enum OktaPasswordResetStrategy

} // namespace RubrikSecurityCloud.Types