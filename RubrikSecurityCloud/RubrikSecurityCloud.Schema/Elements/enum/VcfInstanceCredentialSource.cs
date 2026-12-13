// VcfInstanceCredentialSource.cs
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
    public enum VcfInstanceCredentialSource
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "VCF_INSTANCE_CREDENTIAL_SOURCE_FLEET")]
        VCF_INSTANCE_CREDENTIAL_SOURCE_FLEET,

        [EnumMember(Value = "VCF_INSTANCE_CREDENTIAL_SOURCE_SELF")]
        VCF_INSTANCE_CREDENTIAL_SOURCE_SELF


    } // enum VcfInstanceCredentialSource

} // namespace RubrikSecurityCloud.Types