// DataSizeFormatType.cs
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
    public enum DataSizeFormatType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DATA_SIZE_FORMAT_TYPE_UNSPECIFIED")]
        DATA_SIZE_FORMAT_TYPE_UNSPECIFIED,

        [EnumMember(Value = "STORAGE_UNIT_GB")]
        STORAGE_UNIT_GB,

        [EnumMember(Value = "STORAGE_UNIT_GIB")]
        STORAGE_UNIT_GIB,

        [EnumMember(Value = "STORAGE_UNIT_KB")]
        STORAGE_UNIT_KB,

        [EnumMember(Value = "STORAGE_UNIT_KIB")]
        STORAGE_UNIT_KIB,

        [EnumMember(Value = "STORAGE_UNIT_MB")]
        STORAGE_UNIT_MB,

        [EnumMember(Value = "STORAGE_UNIT_MIB")]
        STORAGE_UNIT_MIB,

        [EnumMember(Value = "STORAGE_UNIT_PB")]
        STORAGE_UNIT_PB,

        [EnumMember(Value = "STORAGE_UNIT_PIB")]
        STORAGE_UNIT_PIB,

        [EnumMember(Value = "STORAGE_UNIT_TB")]
        STORAGE_UNIT_TB,

        [EnumMember(Value = "STORAGE_UNIT_TIB")]
        STORAGE_UNIT_TIB


    } // enum DataSizeFormatType

} // namespace RubrikSecurityCloud.Types