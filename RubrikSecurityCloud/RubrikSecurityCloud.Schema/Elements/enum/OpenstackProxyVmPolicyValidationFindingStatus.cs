// OpenstackProxyVmPolicyValidationFindingStatus.cs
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
    public enum OpenstackProxyVmPolicyValidationFindingStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_COULD_NOT_VALIDATE")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_COULD_NOT_VALIDATE,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_FAIL")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_FAIL,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_PASS")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_PASS,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_WARNING")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_FINDING_STATUS_WARNING


    } // enum OpenstackProxyVmPolicyValidationFindingStatus

} // namespace RubrikSecurityCloud.Types