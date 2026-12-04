// DbParameterGroupDiffStatus.cs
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
    public enum DbParameterGroupDiffStatus
    {
        [EnumMember(Value = "COMPARED")]
        COMPARED,

        [EnumMember(Value = "DESCRIBE_FAILED")]
        DESCRIBE_FAILED,

        [EnumMember(Value = "ENGINE_FAMILY_CHANGED")]
        ENGINE_FAMILY_CHANGED,

        [EnumMember(Value = "NOT_CAPTURED")]
        NOT_CAPTURED,

        [EnumMember(Value = "NOT_COMPUTED")]
        NOT_COMPUTED,

        [EnumMember(Value = "PERMISSION_DENIED")]
        PERMISSION_DENIED,

        [EnumMember(Value = "SKIPPED_MISSING_PERMISSION")]
        SKIPPED_MISSING_PERMISSION,

        [EnumMember(Value = "TIMED_OUT")]
        TIMED_OUT,

        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN


    } // enum DbParameterGroupDiffStatus

} // namespace RubrikSecurityCloud.Types