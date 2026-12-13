// OktaApplicationFilterInclusionRule.cs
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
    public enum OktaApplicationFilterInclusionRule
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_APPLICATION_EXCLUDED")]
        OKTA_APPLICATION_EXCLUDED,

        [EnumMember(Value = "OKTA_APPLICATION_INCLUDED")]
        OKTA_APPLICATION_INCLUDED


    } // enum OktaApplicationFilterInclusionRule

} // namespace RubrikSecurityCloud.Types