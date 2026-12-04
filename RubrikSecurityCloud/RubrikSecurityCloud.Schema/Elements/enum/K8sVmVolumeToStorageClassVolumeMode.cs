// K8sVmVolumeToStorageClassVolumeMode.cs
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
    public enum K8sVmVolumeToStorageClassVolumeMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_AUTO")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_AUTO,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_BLOCK")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_BLOCK,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_FILESYSTEM")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_VOLUME_MODE_FILESYSTEM


    } // enum K8sVmVolumeToStorageClassVolumeMode

} // namespace RubrikSecurityCloud.Types