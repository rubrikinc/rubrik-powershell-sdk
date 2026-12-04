// PredicateType.cs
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
    public enum PredicateType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "NATIVE_TAG")]
        NATIVE_TAG,

        [EnumMember(Value = "OBJECT_ID")]
        OBJECT_ID,

        [EnumMember(Value = "OBJECT_TYPE")]
        OBJECT_TYPE


    } // enum PredicateType

} // namespace RubrikSecurityCloud.Types