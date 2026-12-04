// GcpPcrServiceAccountValidationFailure.cs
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
    public enum GcpPcrServiceAccountValidationFailure
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_INVALID_EMAIL")]
        SA_VALIDATION_FAILURE_INVALID_EMAIL,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_INVALID_TOKEN")]
        SA_VALIDATION_FAILURE_INVALID_TOKEN,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_NONE")]
        SA_VALIDATION_FAILURE_NONE,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_TOKEN_EMAIL_MISMATCH")]
        SA_VALIDATION_FAILURE_TOKEN_EMAIL_MISMATCH,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_TOKEN_EMAIL_UNVERIFIED")]
        SA_VALIDATION_FAILURE_TOKEN_EMAIL_UNVERIFIED,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_TOKEN_EXPIRED")]
        SA_VALIDATION_FAILURE_TOKEN_EXPIRED,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_TOKEN_WRONG_ISSUER")]
        SA_VALIDATION_FAILURE_TOKEN_WRONG_ISSUER,

        [EnumMember(Value = "SA_VALIDATION_FAILURE_UNSPECIFIED")]
        SA_VALIDATION_FAILURE_UNSPECIFIED


    } // enum GcpPcrServiceAccountValidationFailure

} // namespace RubrikSecurityCloud.Types