// ArchivalGroupRekeyStatus.cs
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
    public enum ArchivalGroupRekeyStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ARCHIVAL_GROUP_REKEY_IN_PROGRESS")]
        ARCHIVAL_GROUP_REKEY_IN_PROGRESS,

        [EnumMember(Value = "ARCHIVAL_GROUP_REKEY_STATUS_UNSPECIFIED")]
        ARCHIVAL_GROUP_REKEY_STATUS_UNSPECIFIED,

        [EnumMember(Value = "ARCHIVAL_GROUP_REKEY_SUCCESS")]
        ARCHIVAL_GROUP_REKEY_SUCCESS


    } // enum ArchivalGroupRekeyStatus

} // namespace RubrikSecurityCloud.Types