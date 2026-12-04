// K8sVmStorageMigrationVolumeMode.cs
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
    public enum K8sVmStorageMigrationVolumeMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_AUTO")]
        K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_AUTO,

        [EnumMember(Value = "K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_BLOCK")]
        K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_BLOCK,

        [EnumMember(Value = "K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_FILESYSTEM")]
        K8S_VM_STORAGE_MIGRATION_CONFIG_VOLUME_MODE_FILESYSTEM


    } // enum K8sVmStorageMigrationVolumeMode

} // namespace RubrikSecurityCloud.Types