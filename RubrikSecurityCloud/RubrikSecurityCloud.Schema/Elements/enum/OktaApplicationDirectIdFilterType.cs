// OktaApplicationDirectIdFilterType.cs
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
    public enum OktaApplicationDirectIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_APPLICATION_AUTHENTICATOR_ID")]
        OKTA_APPLICATION_AUTHENTICATOR_ID,

        [EnumMember(Value = "OKTA_APPLICATION_GROUP_ID")]
        OKTA_APPLICATION_GROUP_ID,

        [EnumMember(Value = "OKTA_APPLICATION_RESOURCE_SET_ID")]
        OKTA_APPLICATION_RESOURCE_SET_ID,

        [EnumMember(Value = "OKTA_APPLICATION_STANDARD_ROLE_ASSIGNMENT_ID")]
        OKTA_APPLICATION_STANDARD_ROLE_ASSIGNMENT_ID,

        [EnumMember(Value = "OKTA_APPLICATION_USER_ID")]
        OKTA_APPLICATION_USER_ID


    } // enum OktaApplicationDirectIdFilterType

} // namespace RubrikSecurityCloud.Types