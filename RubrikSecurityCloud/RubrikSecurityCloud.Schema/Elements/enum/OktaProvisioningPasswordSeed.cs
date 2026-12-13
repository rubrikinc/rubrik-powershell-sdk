// OktaProvisioningPasswordSeed.cs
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
    public enum OktaProvisioningPasswordSeed
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_SEED_OKTA")]
        OKTA_PROVISIONING_PASSWORD_SEED_OKTA,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_SEED_RANDOM")]
        OKTA_PROVISIONING_PASSWORD_SEED_RANDOM,

        [EnumMember(Value = "OKTA_PROVISIONING_PASSWORD_SEED_UNSPECIFIED")]
        OKTA_PROVISIONING_PASSWORD_SEED_UNSPECIFIED


    } // enum OktaProvisioningPasswordSeed

} // namespace RubrikSecurityCloud.Types