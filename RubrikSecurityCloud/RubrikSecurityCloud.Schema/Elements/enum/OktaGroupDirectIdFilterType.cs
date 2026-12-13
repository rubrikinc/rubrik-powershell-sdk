// OktaGroupDirectIdFilterType.cs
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
    public enum OktaGroupDirectIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_GROUP_APPLICATION_ID")]
        OKTA_GROUP_APPLICATION_ID,

        [EnumMember(Value = "OKTA_GROUP_RESOURCE_SET_ID")]
        OKTA_GROUP_RESOURCE_SET_ID,

        [EnumMember(Value = "OKTA_GROUP_STANDARD_ROLE_ASSIGNMENT_ID")]
        OKTA_GROUP_STANDARD_ROLE_ASSIGNMENT_ID,

        [EnumMember(Value = "OKTA_GROUP_USER_ID")]
        OKTA_GROUP_USER_ID


    } // enum OktaGroupDirectIdFilterType

} // namespace RubrikSecurityCloud.Types