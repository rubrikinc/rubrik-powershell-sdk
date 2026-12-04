// OpenstackProxyVmPolicyPostOperationAction.cs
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
    public enum OpenstackProxyVmPolicyPostOperationAction
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_DESTROY")]
        OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_DESTROY,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_KEEP_ONLINE")]
        OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_KEEP_ONLINE,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_POWER_OFF")]
        OPENSTACK_PROXY_VM_POLICY_POST_OPERATION_ACTION_POWER_OFF


    } // enum OpenstackProxyVmPolicyPostOperationAction

} // namespace RubrikSecurityCloud.Types