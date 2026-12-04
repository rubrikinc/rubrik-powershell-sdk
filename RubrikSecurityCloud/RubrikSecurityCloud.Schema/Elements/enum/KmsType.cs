// KmsType.cs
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
    public enum KmsType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AWS_KMS")]
        AWS_KMS,

        [EnumMember(Value = "AZURE_KEY_VAULT")]
        AZURE_KEY_VAULT,

        [EnumMember(Value = "GCP_KMS")]
        GCP_KMS,

        [EnumMember(Value = "KMIP_SERVER")]
        KMIP_SERVER,

        [EnumMember(Value = "KMS_TYPE_UNSPECIFIED")]
        KMS_TYPE_UNSPECIFIED


    } // enum KmsType

} // namespace RubrikSecurityCloud.Types