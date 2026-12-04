// K8sVmVolumeToStorageClassAccessMode.cs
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
    public enum K8sVmVolumeToStorageClassAccessMode
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_AUTO")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_AUTO,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_ONLY_MANY")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_ONLY_MANY,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_MANY")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_MANY,

        [EnumMember(Value = "K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_ONCE")]
        K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_ONCE


    } // enum K8sVmVolumeToStorageClassAccessMode

} // namespace RubrikSecurityCloud.Types