// AwsSecretRegionEnabledState.cs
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
    public enum AwsSecretRegionEnabledState
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AWS_SECRET_REGION_DCA_ENABLED")]
        AWS_SECRET_REGION_DCA_ENABLED,

        [EnumMember(Value = "AWS_SECRET_REGION_DISABLED")]
        AWS_SECRET_REGION_DISABLED,

        [EnumMember(Value = "AWS_SECRET_REGION_LCK_ENABLED")]
        AWS_SECRET_REGION_LCK_ENABLED


    } // enum AwsSecretRegionEnabledState

} // namespace RubrikSecurityCloud.Types