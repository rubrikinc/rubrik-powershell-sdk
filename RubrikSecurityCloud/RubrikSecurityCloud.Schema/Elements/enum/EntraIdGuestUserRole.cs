// EntraIdGuestUserRole.cs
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
    public enum EntraIdGuestUserRole
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ENTRA_ID_GUEST_USER_ROLE_GUEST")]
        ENTRA_ID_GUEST_USER_ROLE_GUEST,

        [EnumMember(Value = "ENTRA_ID_GUEST_USER_ROLE_MEMBER")]
        ENTRA_ID_GUEST_USER_ROLE_MEMBER,

        [EnumMember(Value = "ENTRA_ID_GUEST_USER_ROLE_RESTRICTED_GUEST")]
        ENTRA_ID_GUEST_USER_ROLE_RESTRICTED_GUEST,

        [EnumMember(Value = "ENTRA_ID_GUEST_USER_ROLE_UNSPECIFIED")]
        ENTRA_ID_GUEST_USER_ROLE_UNSPECIFIED


    } // enum EntraIdGuestUserRole

} // namespace RubrikSecurityCloud.Types