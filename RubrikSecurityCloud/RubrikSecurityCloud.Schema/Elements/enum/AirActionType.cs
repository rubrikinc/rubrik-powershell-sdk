// AirActionType.cs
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
    public enum AirActionType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTION_TYPE_AGENT_TO_AGENT")]
        ACTION_TYPE_AGENT_TO_AGENT,

        [EnumMember(Value = "ACTION_TYPE_CREATE")]
        ACTION_TYPE_CREATE,

        [EnumMember(Value = "ACTION_TYPE_DELETE")]
        ACTION_TYPE_DELETE,

        [EnumMember(Value = "ACTION_TYPE_PLANNING")]
        ACTION_TYPE_PLANNING,

        [EnumMember(Value = "ACTION_TYPE_READ")]
        ACTION_TYPE_READ,

        [EnumMember(Value = "ACTION_TYPE_UNABLE_TO_DETERMINE")]
        ACTION_TYPE_UNABLE_TO_DETERMINE,

        [EnumMember(Value = "ACTION_TYPE_UNSPECIFIED")]
        ACTION_TYPE_UNSPECIFIED,

        [EnumMember(Value = "ACTION_TYPE_UPDATE")]
        ACTION_TYPE_UPDATE


    } // enum AirActionType

} // namespace RubrikSecurityCloud.Types