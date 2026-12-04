// OktaThreatInsightAction.cs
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
    public enum OktaThreatInsightAction
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "THREAT_INSIGHT_ACTION_AUDIT")]
        THREAT_INSIGHT_ACTION_AUDIT,

        [EnumMember(Value = "THREAT_INSIGHT_ACTION_BLOCK")]
        THREAT_INSIGHT_ACTION_BLOCK,

        [EnumMember(Value = "THREAT_INSIGHT_ACTION_NONE")]
        THREAT_INSIGHT_ACTION_NONE,

        [EnumMember(Value = "THREAT_INSIGHT_ACTION_UNSPECIFIED")]
        THREAT_INSIGHT_ACTION_UNSPECIFIED


    } // enum OktaThreatInsightAction

} // namespace RubrikSecurityCloud.Types