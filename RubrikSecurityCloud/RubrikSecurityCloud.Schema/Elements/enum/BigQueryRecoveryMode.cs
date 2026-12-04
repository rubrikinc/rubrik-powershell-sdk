// BigQueryRecoveryMode.cs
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
    public enum BigQueryRecoveryMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BIG_QUERY_RECOVERY_MODE_PITR")]
        BIG_QUERY_RECOVERY_MODE_PITR,

        [EnumMember(Value = "BIG_QUERY_RECOVERY_MODE_SNAPSHOT_BASED")]
        BIG_QUERY_RECOVERY_MODE_SNAPSHOT_BASED


    } // enum BigQueryRecoveryMode

} // namespace RubrikSecurityCloud.Types