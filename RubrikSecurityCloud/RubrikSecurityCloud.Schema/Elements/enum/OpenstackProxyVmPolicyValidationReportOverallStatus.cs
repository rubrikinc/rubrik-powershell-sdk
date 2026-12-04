// OpenstackProxyVmPolicyValidationReportOverallStatus.cs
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
    public enum OpenstackProxyVmPolicyValidationReportOverallStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_COULD_NOT_VALIDATE")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_COULD_NOT_VALIDATE,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_FAIL")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_FAIL,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_PASS")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_PASS,

        [EnumMember(Value = "OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_WARNING")]
        OPENSTACK_PROXY_VM_POLICY_VALIDATION_REPORT_OVERALL_STATUS_WARNING


    } // enum OpenstackProxyVmPolicyValidationReportOverallStatus

} // namespace RubrikSecurityCloud.Types