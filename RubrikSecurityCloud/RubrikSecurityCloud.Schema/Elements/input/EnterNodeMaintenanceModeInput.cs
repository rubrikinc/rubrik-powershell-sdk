// EnterNodeMaintenanceModeInput.cs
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
    #region EnterNodeMaintenanceModeInput

    public class EnterNodeMaintenanceModeInput: IInput
    {
        #region members

        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("clusterUuid")]
        public System.String? ClusterUuid { get; set; }

        //      C# -> System.String? NodeId
        // GraphQL -> nodeId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("nodeId")]
        public System.String? NodeId { get; set; }

        //      C# -> System.Boolean? IsDryRun
        // GraphQL -> isDryRun: Boolean (scalar)
        [JsonProperty("isDryRun")]
        public System.Boolean? IsDryRun { get; set; }

        //      C# -> System.Boolean? ShouldSkipQuiesce
        // GraphQL -> shouldSkipQuiesce: Boolean (scalar)
        [JsonProperty("shouldSkipQuiesce")]
        public System.Boolean? ShouldSkipQuiesce { get; set; }

        //      C# -> System.Boolean? ShouldSkipPrechecks
        // GraphQL -> shouldSkipPrechecks: Boolean (scalar)
        [JsonProperty("shouldSkipPrechecks")]
        public System.Boolean? ShouldSkipPrechecks { get; set; }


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

    } // class EnterNodeMaintenanceModeInput
    #endregion

} // namespace RubrikSecurityCloud.Types