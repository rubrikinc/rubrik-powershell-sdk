// K8sPostgresSnapshotType.cs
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
    public enum K8sPostgresSnapshotType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "K8S_POSTGRES_SNAPSHOT_TYPE_FULL")]
        K8S_POSTGRES_SNAPSHOT_TYPE_FULL,

        [EnumMember(Value = "K8S_POSTGRES_SNAPSHOT_TYPE_INCREMENTAL")]
        K8S_POSTGRES_SNAPSHOT_TYPE_INCREMENTAL


    } // enum K8sPostgresSnapshotType

} // namespace RubrikSecurityCloud.Types