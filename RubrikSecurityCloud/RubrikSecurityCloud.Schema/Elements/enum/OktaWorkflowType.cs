// OktaWorkflowType.cs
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
    public enum OktaWorkflowType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_ACTION")]
        OKTA_WORKFLOW_TYPE_ACTION,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_API")]
        OKTA_WORKFLOW_TYPE_API,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_APP_EVENT")]
        OKTA_WORKFLOW_TYPE_APP_EVENT,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_AUTHPING")]
        OKTA_WORKFLOW_TYPE_AUTHPING,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_DELEGATED")]
        OKTA_WORKFLOW_TYPE_DELEGATED,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_DEREGISTER")]
        OKTA_WORKFLOW_TYPE_DEREGISTER,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_HELPER")]
        OKTA_WORKFLOW_TYPE_HELPER,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_POLLING_MONITOR")]
        OKTA_WORKFLOW_TYPE_POLLING_MONITOR,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_REGISTER")]
        OKTA_WORKFLOW_TYPE_REGISTER,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_REVOKE")]
        OKTA_WORKFLOW_TYPE_REVOKE,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_SCHEDULED")]
        OKTA_WORKFLOW_TYPE_SCHEDULED,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_UNSPECIFIED")]
        OKTA_WORKFLOW_TYPE_UNSPECIFIED,

        [EnumMember(Value = "OKTA_WORKFLOW_TYPE_WEBHOOK")]
        OKTA_WORKFLOW_TYPE_WEBHOOK


    } // enum OktaWorkflowType

} // namespace RubrikSecurityCloud.Types