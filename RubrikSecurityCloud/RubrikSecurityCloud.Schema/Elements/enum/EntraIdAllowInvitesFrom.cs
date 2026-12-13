// EntraIdAllowInvitesFrom.cs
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
    public enum EntraIdAllowInvitesFrom
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_AND_GUEST_INVITERS")]
        ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_AND_GUEST_INVITERS,

        [EnumMember(Value = "ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_GUEST_INVITERS_AND_ALL_MEMBERS")]
        ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_GUEST_INVITERS_AND_ALL_MEMBERS,

        [EnumMember(Value = "ENTRA_ID_ALLOW_INVITES_FROM_EVERYONE")]
        ENTRA_ID_ALLOW_INVITES_FROM_EVERYONE,

        [EnumMember(Value = "ENTRA_ID_ALLOW_INVITES_FROM_NONE")]
        ENTRA_ID_ALLOW_INVITES_FROM_NONE,

        [EnumMember(Value = "ENTRA_ID_ALLOW_INVITES_FROM_UNSPECIFIED")]
        ENTRA_ID_ALLOW_INVITES_FROM_UNSPECIFIED


    } // enum EntraIdAllowInvitesFrom

} // namespace RubrikSecurityCloud.Types