// K8sVmVolumeToStorageClassInput.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region K8sVmVolumeToStorageClassInput

    public class K8sVmVolumeToStorageClassInput: IInput
    {
        #region members

        //      C# -> K8sVmVolumeToStorageClassVolumeMode? VolumeMode
        // GraphQL -> volumeMode: K8sVmVolumeToStorageClassVolumeMode (enum)
        [JsonProperty("volumeMode")]
        public K8sVmVolumeToStorageClassVolumeMode? VolumeMode { get; set; }

        //      C# -> System.String? StorageClassName
        // GraphQL -> storageClassName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("storageClassName")]
        public System.String? StorageClassName { get; set; }

        //      C# -> System.String? DestinationPvcName
        // GraphQL -> destinationPvcName: String (scalar)
        [JsonProperty("destinationPvcName")]
        public System.String? DestinationPvcName { get; set; }

        //      C# -> K8sVmVolumeToStorageClassAccessMode? AccessMode
        // GraphQL -> accessMode: K8sVmVolumeToStorageClassAccessMode (enum)
        [JsonProperty("accessMode")]
        public K8sVmVolumeToStorageClassAccessMode? AccessMode { get; set; }

        //      C# -> System.String? SourceVolumeName
        // GraphQL -> sourceVolumeName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("sourceVolumeName")]
        public System.String? SourceVolumeName { get; set; }


        #endregion

    
        #region methods
        public dynamic GetInputObject()
        {
            IDictionary<string, object> d = new System.Dynamic.ExpandoObject();

            var properties = GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (var propertyInfo in properties)
            {
                var value = propertyInfo.GetValue(this);
                var defaultValue = propertyInfo.PropertyType.IsValueType ? Activator.CreateInstance(propertyInfo.PropertyType) : null;

                var requiredProp = propertyInfo.GetCustomAttributes(typeof(JsonRequiredAttribute), false).Length > 0;

                if (requiredProp || value != defaultValue)
                {
                    d[propertyInfo.Name] = value;
                }
            }
            return d;
        }
        #endregion

    } // class K8sVmVolumeToStorageClassInput
    #endregion

} // namespace RubrikSecurityCloud.Types