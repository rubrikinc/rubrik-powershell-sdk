// OktaPolicySortByField.cs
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
    public enum OktaPolicySortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "POLICY_SORT_BY_APPLICATION_COUNT")]
        POLICY_SORT_BY_APPLICATION_COUNT,

        [EnumMember(Value = "POLICY_SORT_BY_AUTHENTICATOR_COUNT")]
        POLICY_SORT_BY_AUTHENTICATOR_COUNT,

        [EnumMember(Value = "POLICY_SORT_BY_INCLUDED_GROUP_COUNT")]
        POLICY_SORT_BY_INCLUDED_GROUP_COUNT,

        [EnumMember(Value = "POLICY_SORT_BY_LAST_UPDATED_DATE")]
        POLICY_SORT_BY_LAST_UPDATED_DATE,

        [EnumMember(Value = "POLICY_SORT_BY_NAME")]
        POLICY_SORT_BY_NAME,

        [EnumMember(Value = "POLICY_SORT_BY_PRIORITY")]
        POLICY_SORT_BY_PRIORITY,

        [EnumMember(Value = "POLICY_SORT_BY_TYPE")]
        POLICY_SORT_BY_TYPE,

        [EnumMember(Value = "POLICY_SORT_BY_UNSPECIFIED")]
        POLICY_SORT_BY_UNSPECIFIED


    } // enum OktaPolicySortByField

} // namespace RubrikSecurityCloud.Types