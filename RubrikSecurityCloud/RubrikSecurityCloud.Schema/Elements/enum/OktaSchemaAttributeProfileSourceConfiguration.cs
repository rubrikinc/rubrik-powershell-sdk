// OktaSchemaAttributeProfileSourceConfiguration.cs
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
    public enum OktaSchemaAttributeProfileSourceConfiguration
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_INHERIT_FROM_OKTA")]
        SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_INHERIT_FROM_OKTA,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_INHERIT_FROM_PROFILE_SOURCE")]
        SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_INHERIT_FROM_PROFILE_SOURCE,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_OVERRIDE_PROFILE_SOURCE")]
        SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_OVERRIDE_PROFILE_SOURCE,

        [EnumMember(Value = "SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_UNSPECIFIED")]
        SCHEMA_ATTRIBUTE_PROFILE_SOURCE_CONFIGURATION_UNSPECIFIED


    } // enum OktaSchemaAttributeProfileSourceConfiguration

} // namespace RubrikSecurityCloud.Types