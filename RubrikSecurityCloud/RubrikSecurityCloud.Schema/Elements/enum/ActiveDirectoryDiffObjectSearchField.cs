// ActiveDirectoryDiffObjectSearchField.cs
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
    public enum ActiveDirectoryDiffObjectSearchField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ACTIVE_DIRECTORY_DIFF_OBJECT_SEARCH_FIELD_UNSPECIFIED")]
        ACTIVE_DIRECTORY_DIFF_OBJECT_SEARCH_FIELD_UNSPECIFIED,

        [EnumMember(Value = "OBJECT_NAME")]
        OBJECT_NAME,

        [EnumMember(Value = "OU_PATH")]
        OU_PATH


    } // enum ActiveDirectoryDiffObjectSearchField

} // namespace RubrikSecurityCloud.Types