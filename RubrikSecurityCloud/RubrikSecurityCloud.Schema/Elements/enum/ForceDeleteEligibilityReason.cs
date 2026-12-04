// ForceDeleteEligibilityReason.cs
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
    public enum ForceDeleteEligibilityReason
    {
        [EnumMember(Value = "CONNECTED_ACCOUNT_NOT_ALLOWED")]
        CONNECTED_ACCOUNT_NOT_ALLOWED,

        [EnumMember(Value = "NON_CNP_ACCOUNT_NOT_SUPPORTED")]
        NON_CNP_ACCOUNT_NOT_SUPPORTED,

        [EnumMember(Value = "PENDING_ARCHIVAL_SLA_CLEANUP")]
        PENDING_ARCHIVAL_SLA_CLEANUP,

        [EnumMember(Value = "PENDING_EXOCOMPUTE_MAPPING_CLEANUP")]
        PENDING_EXOCOMPUTE_MAPPING_CLEANUP,

        [EnumMember(Value = "PENDING_REPLICATION_SLA_CLEANUP")]
        PENDING_REPLICATION_SLA_CLEANUP,

        [EnumMember(Value = "REQUIREMENTS_SATISFIED")]
        REQUIREMENTS_SATISFIED,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN


    } // enum ForceDeleteEligibilityReason

} // namespace RubrikSecurityCloud.Types