// SystemTagObjectType.cs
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
    public enum SystemTagObjectType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "MSSQL_OBJECT_TYPE")]
        MSSQL_OBJECT_TYPE,

        [EnumMember(Value = "VSPHERE_OBJECT_TYPE")]
        VSPHERE_OBJECT_TYPE


    } // enum SystemTagObjectType

} // namespace RubrikSecurityCloud.Types