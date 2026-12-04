// AzureDevOpsProjectNameValidationErrorReason.cs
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
    public enum AzureDevOpsProjectNameValidationErrorReason
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_ALREADY_EXISTS")]
        AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_ALREADY_EXISTS,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_INVALID_CHARACTERS")]
        AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_INVALID_CHARACTERS,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_LENGTH_EXCEEDED")]
        AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_LENGTH_EXCEEDED,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_RESERVED_NAME")]
        AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_RESERVED_NAME,

        [EnumMember(Value = "AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_UNSPECIFIED")]
        AZURE_DEVOPS_PROJECT_NAME_VALIDATION_ERROR_REASON_UNSPECIFIED


    } // enum AzureDevOpsProjectNameValidationErrorReason

} // namespace RubrikSecurityCloud.Types