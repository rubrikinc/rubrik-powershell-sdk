// CrpMonitoringStatus.cs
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
    public enum CrpMonitoringStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MONITORED")]
        MONITORED,

        [EnumMember(Value = "SETUP_NEEDED_ACCOUNT_NOT_CONNECTED")]
        SETUP_NEEDED_ACCOUNT_NOT_CONNECTED,

        [EnumMember(Value = "SETUP_NEEDED_CLOUDTRAIL_NOT_CONNECTED")]
        SETUP_NEEDED_CLOUDTRAIL_NOT_CONNECTED,

        [EnumMember(Value = "SETUP_NEEDED_REGION_NOT_ADDED")]
        SETUP_NEEDED_REGION_NOT_ADDED,

        [EnumMember(Value = "SETUP_NEEDED_SLA_DOMAIN_NOT_ASSIGNED")]
        SETUP_NEEDED_SLA_DOMAIN_NOT_ASSIGNED,

        [EnumMember(Value = "UNMONITORED")]
        UNMONITORED


    } // enum CrpMonitoringStatus

} // namespace RubrikSecurityCloud.Types