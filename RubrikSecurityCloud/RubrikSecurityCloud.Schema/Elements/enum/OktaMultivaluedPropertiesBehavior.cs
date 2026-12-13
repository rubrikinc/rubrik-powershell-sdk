// OktaMultivaluedPropertiesBehavior.cs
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
    public enum OktaMultivaluedPropertiesBehavior
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MERGE_VALUES")]
        MERGE_VALUES,

        [EnumMember(Value = "MULTIVALUED_BEHAVIOR_UNSPECIFIED")]
        MULTIVALUED_BEHAVIOR_UNSPECIFIED,

        [EnumMember(Value = "OVERWRITE_VALUES")]
        OVERWRITE_VALUES


    } // enum OktaMultivaluedPropertiesBehavior

} // namespace RubrikSecurityCloud.Types