// ThreatMonitoringMatchState.cs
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
    public enum ThreatMonitoringMatchState
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "FALSE_POSITIVE")]
        FALSE_POSITIVE,

        [EnumMember(Value = "INTERNAL_TESTING")]
        INTERNAL_TESTING,

        [EnumMember(Value = "NEW_MATCH")]
        NEW_MATCH,

        [EnumMember(Value = "QUARANTINED")]
        QUARANTINED


    } // enum ThreatMonitoringMatchState

} // namespace RubrikSecurityCloud.Types