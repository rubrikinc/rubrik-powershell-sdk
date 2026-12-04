// KmsMappingProvisioningStatus.cs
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
    public enum KmsMappingProvisioningStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "KMS_MAPPING_PROVISIONING_STATUS_CONNECTED")]
        KMS_MAPPING_PROVISIONING_STATUS_CONNECTED,

        [EnumMember(Value = "KMS_MAPPING_PROVISIONING_STATUS_CONNECTING")]
        KMS_MAPPING_PROVISIONING_STATUS_CONNECTING,

        [EnumMember(Value = "KMS_MAPPING_PROVISIONING_STATUS_DISABLING")]
        KMS_MAPPING_PROVISIONING_STATUS_DISABLING,

        [EnumMember(Value = "KMS_MAPPING_PROVISIONING_STATUS_FAILED")]
        KMS_MAPPING_PROVISIONING_STATUS_FAILED,

        [EnumMember(Value = "KMS_MAPPING_PROVISIONING_STATUS_UNSPECIFIED")]
        KMS_MAPPING_PROVISIONING_STATUS_UNSPECIFIED


    } // enum KmsMappingProvisioningStatus

} // namespace RubrikSecurityCloud.Types