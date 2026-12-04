// OpenstackProxyVmPolicyBootMethod.cs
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
    public enum OpenstackProxyVmPolicyBootMethod
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_BOOT_METHOD_CINDER_VOLUME")]
        OPENSTACK_PROXY_VM_POLICY_BOOT_METHOD_CINDER_VOLUME,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_BOOT_METHOD_EPHEMERAL_DISK")]
        OPENSTACK_PROXY_VM_POLICY_BOOT_METHOD_EPHEMERAL_DISK


    } // enum OpenstackProxyVmPolicyBootMethod

} // namespace RubrikSecurityCloud.Types