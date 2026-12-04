// WorkloadFilter.cs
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
    #region WorkloadFilter

    public class WorkloadFilter: IInput
    {
        #region members

        //      C# -> List<System.String>? ClusterUuids
        // GraphQL -> clusterUuids: [String!] (scalar)
        [JsonProperty("clusterUuids")]
        public List<System.String>? ClusterUuids { get; set; }

        //      C# -> System.Boolean? IsLocal
        // GraphQL -> isLocal: Boolean (scalar)
        [JsonProperty("isLocal")]
        public System.Boolean? IsLocal { get; set; }

        //      C# -> System.String? LocationId
        // GraphQL -> locationId: String (scalar)
        [JsonProperty("locationId")]
        public System.String? LocationId { get; set; }

        //      C# -> List<System.String>? ObjectTypes
        // GraphQL -> objectTypes: [String!] (scalar)
        [JsonProperty("objectTypes")]
        public List<System.String>? ObjectTypes { get; set; }

        //      C# -> List<System.String>? OrgIds
        // GraphQL -> orgIds: [String!] (scalar)
        [JsonProperty("orgIds")]
        public List<System.String>? OrgIds { get; set; }

        //      C# -> System.Boolean? ShouldIncludeRelics
        // GraphQL -> shouldIncludeRelics: Boolean (scalar)
        [JsonProperty("shouldIncludeRelics")]
        public System.Boolean? ShouldIncludeRelics { get; set; }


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

    } // class WorkloadFilter
    #endregion

} // namespace RubrikSecurityCloud.Types