// OktaWorkflowStatus.cs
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
    public enum OktaWorkflowStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "OKTA_WORKFLOW_STATUS_ACTIVE")]
        OKTA_WORKFLOW_STATUS_ACTIVE,

        [EnumMember(Value = "OKTA_WORKFLOW_STATUS_INACTIVE")]
        OKTA_WORKFLOW_STATUS_INACTIVE,

        [EnumMember(Value = "OKTA_WORKFLOW_STATUS_UNSPECIFIED")]
        OKTA_WORKFLOW_STATUS_UNSPECIFIED


    } // enum OktaWorkflowStatus

} // namespace RubrikSecurityCloud.Types