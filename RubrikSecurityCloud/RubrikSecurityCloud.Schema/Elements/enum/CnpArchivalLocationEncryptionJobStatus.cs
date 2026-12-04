// CnpArchivalLocationEncryptionJobStatus.cs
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
    public enum CnpArchivalLocationEncryptionJobStatus
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_FAILED")]
        CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_FAILED,

        [EnumMember(Value = "CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_IN_PROGRESS")]
        CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_IN_PROGRESS,

        [EnumMember(Value = "CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_QUEUED")]
        CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_QUEUED,

        [EnumMember(Value = "CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_SUCCEEDED")]
        CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_SUCCEEDED,

        [EnumMember(Value = "CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_UNSPECIFIED")]
        CNP_ARCHIVAL_LOCATION_ENCRYPTION_JOB_STATUS_UNSPECIFIED


    } // enum CnpArchivalLocationEncryptionJobStatus

} // namespace RubrikSecurityCloud.Types