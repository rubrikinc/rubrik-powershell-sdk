// Ec2HttpTokensState.cs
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
    public enum Ec2HttpTokensState
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EC2_HTTP_TOKENS_STATE_OPTIONAL")]
        EC2_HTTP_TOKENS_STATE_OPTIONAL,

        [EnumMember(Value = "EC2_HTTP_TOKENS_STATE_REQUIRED")]
        EC2_HTTP_TOKENS_STATE_REQUIRED


    } // enum Ec2HttpTokensState

} // namespace RubrikSecurityCloud.Types