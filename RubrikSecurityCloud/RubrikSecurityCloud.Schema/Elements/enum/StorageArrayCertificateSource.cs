// StorageArrayCertificateSource.cs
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
    public enum StorageArrayCertificateSource
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "STORAGE_ARRAY_CERTIFICATE_SOURCE_SUPPLIED")]
        STORAGE_ARRAY_CERTIFICATE_SOURCE_SUPPLIED,

        [EnumMember(Value = "STORAGE_ARRAY_CERTIFICATE_SOURCE_TRUST_ON_FIRST_USE")]
        STORAGE_ARRAY_CERTIFICATE_SOURCE_TRUST_ON_FIRST_USE


    } // enum StorageArrayCertificateSource

} // namespace RubrikSecurityCloud.Types