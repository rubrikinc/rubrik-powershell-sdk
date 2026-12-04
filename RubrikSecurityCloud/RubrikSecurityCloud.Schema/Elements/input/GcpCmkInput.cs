// GcpCmkInput.cs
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
    #region GcpCmkInput

    public class GcpCmkInput: IInput
    {
        #region members

        //      C# -> System.String? KeyRingName
        // GraphQL -> keyRingName: String (scalar)
        [JsonProperty("keyRingName")]
        public System.String? KeyRingName { get; set; }

        //      C# -> System.String? KeyName
        // GraphQL -> keyName: String (scalar)
        [JsonProperty("keyName")]
        public System.String? KeyName { get; set; }

        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion (enum)
        [JsonProperty("region")]
        public GcpRegion? Region { get; set; }

        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String (scalar)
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

    } // class GcpCmkInput
    #endregion

} // namespace RubrikSecurityCloud.Types