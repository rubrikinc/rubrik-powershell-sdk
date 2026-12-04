// OktaSchemaAttributeType.cs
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
    public enum OktaSchemaAttributeType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_TYPE_BASE")]
        SCHEMA_ATTRIBUTE_TYPE_BASE,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_TYPE_CUSTOM")]
        SCHEMA_ATTRIBUTE_TYPE_CUSTOM,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_TYPE_UNSPECIFIED")]
        SCHEMA_ATTRIBUTE_TYPE_UNSPECIFIED


    } // enum OktaSchemaAttributeType

} // namespace RubrikSecurityCloud.Types