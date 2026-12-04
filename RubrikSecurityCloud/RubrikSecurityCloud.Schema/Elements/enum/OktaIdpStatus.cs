// OktaIdpStatus.cs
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
    public enum OktaIdpStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_IDP_STATUS_ACTIVE")]
        OKTA_IDP_STATUS_ACTIVE,

        [EnumMember(Value = "OKTA_IDP_STATUS_INACTIVE")]
        OKTA_IDP_STATUS_INACTIVE,

        [EnumMember(Value = "OKTA_IDP_STATUS_UNSPECIFIED")]
        OKTA_IDP_STATUS_UNSPECIFIED


    } // enum OktaIdpStatus

} // namespace RubrikSecurityCloud.Types