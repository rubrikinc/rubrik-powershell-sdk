// OktaApplicationStatus.cs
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
    public enum OktaApplicationStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_APP")]
        ACTIVE_APP,

        [EnumMember(Value = "INACTIVE_APP")]
        INACTIVE_APP


    } // enum OktaApplicationStatus

} // namespace RubrikSecurityCloud.Types