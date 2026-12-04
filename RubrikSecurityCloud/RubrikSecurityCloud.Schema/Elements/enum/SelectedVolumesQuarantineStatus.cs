// SelectedVolumesQuarantineStatus.cs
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
    public enum SelectedVolumesQuarantineStatus
    {
        [EnumMember(Value = "NOT_QUARANTINED")]
        NOT_QUARANTINED,

        [EnumMember(Value = "QUARANTINED")]
        QUARANTINED,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN


    } // enum SelectedVolumesQuarantineStatus

} // namespace RubrikSecurityCloud.Types