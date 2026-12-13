// OktaProvisioningUsernameFormat.cs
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
    public enum OktaProvisioningUsernameFormat
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_PROVISIONING_USERNAME_FORMAT_CUSTOM")]
        OKTA_PROVISIONING_USERNAME_FORMAT_CUSTOM,

        [EnumMember(Value = "OKTA_PROVISIONING_USERNAME_FORMAT_EMAIL")]
        OKTA_PROVISIONING_USERNAME_FORMAT_EMAIL,

        [EnumMember(Value = "OKTA_PROVISIONING_USERNAME_FORMAT_UNSPECIFIED")]
        OKTA_PROVISIONING_USERNAME_FORMAT_UNSPECIFIED


    } // enum OktaProvisioningUsernameFormat

} // namespace RubrikSecurityCloud.Types