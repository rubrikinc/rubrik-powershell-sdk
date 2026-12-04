// GitHubPersonalAccessTokenStatus.cs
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
    public enum GitHubPersonalAccessTokenStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GITHUB_PAT_STATUS_ACTIVE")]
        GITHUB_PAT_STATUS_ACTIVE,

        [EnumMember(Value = "GITHUB_PAT_STATUS_EXPIRED")]
        GITHUB_PAT_STATUS_EXPIRED,

        [EnumMember(Value = "GITHUB_PAT_STATUS_INVALID")]
        GITHUB_PAT_STATUS_INVALID,

        [EnumMember(Value = "GITHUB_PAT_STATUS_MISSING_SCOPES")]
        GITHUB_PAT_STATUS_MISSING_SCOPES,

        [EnumMember(Value = "GITHUB_PAT_STATUS_SSO_NOT_AUTHORIZED")]
        GITHUB_PAT_STATUS_SSO_NOT_AUTHORIZED,

        [EnumMember(Value = "GITHUB_PAT_STATUS_UNSPECIFIED")]
        GITHUB_PAT_STATUS_UNSPECIFIED


    } // enum GitHubPersonalAccessTokenStatus

} // namespace RubrikSecurityCloud.Types