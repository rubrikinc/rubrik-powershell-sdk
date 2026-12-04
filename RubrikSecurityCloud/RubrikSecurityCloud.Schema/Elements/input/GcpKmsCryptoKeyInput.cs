// GcpKmsCryptoKeyInput.cs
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
    #region GcpKmsCryptoKeyInput

    public class GcpKmsCryptoKeyInput: IInput
    {
        #region members

        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("key")]
        public System.String? Key { get; set; }

        //      C# -> System.String? KeyRing
        // GraphQL -> keyRing: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("keyRing")]
        public System.String? KeyRing { get; set; }

        //      C# -> GcpKmsLocation? Location
        // GraphQL -> location: GcpKmsLocation! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("location")]
        public GcpKmsLocation? Location { get; set; }

        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("projectNativeId")]
        public System.String? ProjectNativeId { get; set; }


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

    } // class GcpKmsCryptoKeyInput
    #endregion

} // namespace RubrikSecurityCloud.Types