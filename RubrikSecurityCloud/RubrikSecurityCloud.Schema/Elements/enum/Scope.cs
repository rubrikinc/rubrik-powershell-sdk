// Scope.cs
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
    public enum Scope
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GCP_PROJECT_SCOPE")]
        GCP_PROJECT_SCOPE,

        [EnumMember(Value = "GCP_PROJECT_WITH_CONDITIONS_SCOPE")]
        GCP_PROJECT_WITH_CONDITIONS_SCOPE,

        [EnumMember(Value = "RESOURCE_GROUP_SCOPE")]
        RESOURCE_GROUP_SCOPE,

        [EnumMember(Value = "SCOPE_UNSPECIFIED")]
        SCOPE_UNSPECIFIED,

        [EnumMember(Value = "SUBSCRIPTION_SCOPE")]
        SUBSCRIPTION_SCOPE


    } // enum Scope

} // namespace RubrikSecurityCloud.Types