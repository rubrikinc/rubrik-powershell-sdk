// OktaSchemaAttributeSortByField.cs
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
    public enum OktaSchemaAttributeSortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_SORT_BY_ATTRIBUTE_TYPE")]
        SCHEMA_ATTRIBUTE_SORT_BY_ATTRIBUTE_TYPE,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_SORT_BY_LABEL")]
        SCHEMA_ATTRIBUTE_SORT_BY_LABEL,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_SORT_BY_PROFILE_SOURCE_CONFIGURATION")]
        SCHEMA_ATTRIBUTE_SORT_BY_PROFILE_SOURCE_CONFIGURATION,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_SORT_BY_UNSPECIFIED")]
        SCHEMA_ATTRIBUTE_SORT_BY_UNSPECIFIED,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_SORT_BY_VARIABLE_NAME")]
        SCHEMA_ATTRIBUTE_SORT_BY_VARIABLE_NAME


    } // enum OktaSchemaAttributeSortByField

} // namespace RubrikSecurityCloud.Types