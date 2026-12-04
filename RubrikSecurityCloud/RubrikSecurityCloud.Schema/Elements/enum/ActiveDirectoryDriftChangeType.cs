// ActiveDirectoryDriftChangeType.cs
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
    public enum ActiveDirectoryDriftChangeType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DRIFT_CHANGE_TYPE_UNSPECIFIED")]
        ACTIVE_DIRECTORY_DRIFT_CHANGE_TYPE_UNSPECIFIED,

        [EnumMember(Value = "CREATED")]
        CREATED,

        [EnumMember(Value = "DELETED")]
        DELETED,

        [EnumMember(Value = "MODIFIED")]
        MODIFIED,

        [EnumMember(Value = "MOVED")]
        MOVED


    } // enum ActiveDirectoryDriftChangeType

} // namespace RubrikSecurityCloud.Types