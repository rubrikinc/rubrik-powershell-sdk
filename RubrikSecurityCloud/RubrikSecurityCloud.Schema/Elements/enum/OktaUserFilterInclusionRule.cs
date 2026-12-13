// OktaUserFilterInclusionRule.cs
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
    public enum OktaUserFilterInclusionRule
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_USER_ALL")]
        OKTA_USER_ALL,

        [EnumMember(Value = "OKTA_USER_EXCLUDED")]
        OKTA_USER_EXCLUDED,

        [EnumMember(Value = "OKTA_USER_INCLUDED")]
        OKTA_USER_INCLUDED


    } // enum OktaUserFilterInclusionRule

} // namespace RubrikSecurityCloud.Types