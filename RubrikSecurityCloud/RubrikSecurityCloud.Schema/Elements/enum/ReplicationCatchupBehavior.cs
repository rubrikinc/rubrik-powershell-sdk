// ReplicationCatchupBehavior.cs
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
    public enum ReplicationCatchupBehavior
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "PRIORITIZE_RECENT_SNAPSHOTS")]
        PRIORITIZE_RECENT_SNAPSHOTS,

        [EnumMember(Value = "REPLICATE_ALL_IN_ORDER")]
        REPLICATE_ALL_IN_ORDER,

        [EnumMember(Value = "REPLICATION_CATCHUP_BEHAVIOR_UNSPECIFIED")]
        REPLICATION_CATCHUP_BEHAVIOR_UNSPECIFIED


    } // enum ReplicationCatchupBehavior

} // namespace RubrikSecurityCloud.Types