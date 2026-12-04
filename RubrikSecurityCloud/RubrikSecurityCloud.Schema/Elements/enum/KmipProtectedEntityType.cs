// KmipProtectedEntityType.cs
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
    public enum KmipProtectedEntityType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "KMIP_PROTECTED_ENTITY_TYPE_CDM")]
        KMIP_PROTECTED_ENTITY_TYPE_CDM,

        [EnumMember(Value = "KMIP_PROTECTED_ENTITY_TYPE_RSCP_CLUSTER")]
        KMIP_PROTECTED_ENTITY_TYPE_RSCP_CLUSTER,

        [EnumMember(Value = "KMIP_PROTECTED_ENTITY_TYPE_UNSPECIFIED")]
        KMIP_PROTECTED_ENTITY_TYPE_UNSPECIFIED


    } // enum KmipProtectedEntityType

} // namespace RubrikSecurityCloud.Types