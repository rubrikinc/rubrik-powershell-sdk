// AwsNativeEc2VolumePropertiesInput.cs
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
    #region AwsNativeEc2VolumePropertiesInput

    public class AwsNativeEc2VolumePropertiesInput: IInput
    {
        #region members

        //      C# -> System.String? DevicePath
        // GraphQL -> devicePath: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("devicePath")]
        public System.String? DevicePath { get; set; }

        //      C# -> System.String? SourceVolumeNativeId
        // GraphQL -> sourceVolumeNativeId: String (scalar)
        [JsonProperty("sourceVolumeNativeId")]
        public System.String? SourceVolumeNativeId { get; set; }

        //      C# -> System.Boolean? DeleteOnTermination
        // GraphQL -> deleteOnTermination: Boolean (scalar)
        [JsonProperty("deleteOnTermination")]
        public System.Boolean? DeleteOnTermination { get; set; }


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

    } // class AwsNativeEc2VolumePropertiesInput
    #endregion

} // namespace RubrikSecurityCloud.Types