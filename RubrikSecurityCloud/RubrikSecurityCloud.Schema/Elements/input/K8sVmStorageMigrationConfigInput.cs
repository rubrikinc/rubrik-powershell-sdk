// K8sVmStorageMigrationConfigInput.cs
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
    #region K8sVmStorageMigrationConfigInput

    public class K8sVmStorageMigrationConfigInput: IInput
    {
        #region members

        //      C# -> List<K8sVmVolumeToStorageClassInput>? VolumeStorageClassMappings
        // GraphQL -> volumeStorageClassMappings: [K8sVmVolumeToStorageClassInput!] (input)
        [JsonProperty("volumeStorageClassMappings")]
        public List<K8sVmVolumeToStorageClassInput>? VolumeStorageClassMappings { get; set; }

        //      C# -> K8sVmStorageMigrationVolumeMode? VolumeMode
        // GraphQL -> volumeMode: K8sVmStorageMigrationVolumeMode (enum)
        [JsonProperty("volumeMode")]
        public K8sVmStorageMigrationVolumeMode? VolumeMode { get; set; }

        //      C# -> System.String? StorageClassName
        // GraphQL -> storageClassName: String (scalar)
        [JsonProperty("storageClassName")]
        public System.String? StorageClassName { get; set; }

        //      C# -> K8sVmStorageMigrationAccessMode? AccessMode
        // GraphQL -> accessMode: K8sVmStorageMigrationAccessMode (enum)
        [JsonProperty("accessMode")]
        public K8sVmStorageMigrationAccessMode? AccessMode { get; set; }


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

    } // class K8sVmStorageMigrationConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types