// DataLocationType.cs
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
    public enum DataLocationType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CDM_ARCHIVAL_LOCATION")]
        CDM_ARCHIVAL_LOCATION,

        [EnumMember(Value = "CLUSTER")]
        CLUSTER,

        [EnumMember(Value = "CNP_STORAGE_LOCATION")]
        CNP_STORAGE_LOCATION,

        [EnumMember(Value = "DATA_LOCATION_TYPE_UNSPECIFIED")]
        DATA_LOCATION_TYPE_UNSPECIFIED,

        [EnumMember(Value = "ENTRAID_EXOCLUSTER")]
        ENTRAID_EXOCLUSTER,

        [EnumMember(Value = "M365_EXOCLUSTER")]
        M365_EXOCLUSTER


    } // enum DataLocationType

} // namespace RubrikSecurityCloud.Types