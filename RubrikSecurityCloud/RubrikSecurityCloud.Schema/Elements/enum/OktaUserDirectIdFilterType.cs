// OktaUserDirectIdFilterType.cs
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
    public enum OktaUserDirectIdFilterType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_USER_APPLICATION_ID")]
        OKTA_USER_APPLICATION_ID,

        [EnumMember(Value = "OKTA_USER_GROUP_ID")]
        OKTA_USER_GROUP_ID


    } // enum OktaUserDirectIdFilterType

} // namespace RubrikSecurityCloud.Types