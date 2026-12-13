// OktaGroupFilterInclusionRule.cs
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
    public enum OktaGroupFilterInclusionRule
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_GROUP_EXCLUDED")]
        OKTA_GROUP_EXCLUDED,

        [EnumMember(Value = "OKTA_GROUP_INCLUDED")]
        OKTA_GROUP_INCLUDED


    } // enum OktaGroupFilterInclusionRule

} // namespace RubrikSecurityCloud.Types