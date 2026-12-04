// AgentCloudAuthorizationStatus.cs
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
    public enum AgentCloudAuthorizationStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AUTHORIZED")]
        AUTHORIZED,

        [EnumMember(Value = "UNAUTHORIZED")]
        UNAUTHORIZED,

        [EnumMember(Value = "UNREVIEWED")]
        UNREVIEWED


    } // enum AgentCloudAuthorizationStatus

} // namespace RubrikSecurityCloud.Types