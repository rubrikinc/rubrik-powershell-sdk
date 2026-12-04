// UpdateCloudNativeGcpStorageSettingInput.cs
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
    #region UpdateCloudNativeGcpStorageSettingInput

    public class UpdateCloudNativeGcpStorageSettingInput: IInput
    {
        #region members

        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> GcpStorageClass? StorageClass
        // GraphQL -> storageClass: GcpStorageClass! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("storageClass")]
        public GcpStorageClass? StorageClass { get; set; }

        //      C# -> TagsInput? BucketLabels
        // GraphQL -> bucketLabels: TagsInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("bucketLabels")]
        public TagsInput? BucketLabels { get; set; }

        //      C# -> List<GcpCmkInput>? CmkInfo
        // GraphQL -> cmkInfo: [GcpCmkInput!] (input)
        [JsonProperty("cmkInfo")]
        public List<GcpCmkInput>? CmkInfo { get; set; }

        //      C# -> GcpBucketNetworkAccess? BucketNetworkAccess
        // GraphQL -> bucketNetworkAccess: GcpBucketNetworkAccess (enum)
        [JsonProperty("bucketNetworkAccess")]
        public GcpBucketNetworkAccess? BucketNetworkAccess { get; set; }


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

    } // class UpdateCloudNativeGcpStorageSettingInput
    #endregion

} // namespace RubrikSecurityCloud.Types