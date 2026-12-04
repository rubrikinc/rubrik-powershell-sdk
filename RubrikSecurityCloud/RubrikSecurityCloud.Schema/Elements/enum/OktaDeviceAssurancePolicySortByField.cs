// OktaDeviceAssurancePolicySortByField.cs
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
    public enum OktaDeviceAssurancePolicySortByField
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DEVICE_ASSURANCE_POLICY_SORT_BY_NAME")]
        DEVICE_ASSURANCE_POLICY_SORT_BY_NAME,

        [EnumMember(Value = "DEVICE_ASSURANCE_POLICY_SORT_BY_PLATFORM")]
        DEVICE_ASSURANCE_POLICY_SORT_BY_PLATFORM,

        [EnumMember(Value = "DEVICE_ASSURANCE_POLICY_SORT_BY_POLICIES_COUNT")]
        DEVICE_ASSURANCE_POLICY_SORT_BY_POLICIES_COUNT,

        [EnumMember(Value = "DEVICE_ASSURANCE_POLICY_SORT_BY_UNSPECIFIED")]
        DEVICE_ASSURANCE_POLICY_SORT_BY_UNSPECIFIED


    } // enum OktaDeviceAssurancePolicySortByField

} // namespace RubrikSecurityCloud.Types