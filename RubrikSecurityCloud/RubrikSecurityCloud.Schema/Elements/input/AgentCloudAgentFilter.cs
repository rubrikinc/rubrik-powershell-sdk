// AgentCloudAgentFilter.cs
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
    #region AgentCloudAgentFilter

    public class AgentCloudAgentFilter: IInput
    {
        #region members

        //      C# -> List<System.String>? Ids
        // GraphQL -> ids: [UUID!] (scalar)
        [JsonProperty("ids")]
        public List<System.String>? Ids { get; set; }

        //      C# -> System.String? NameSearch
        // GraphQL -> nameSearch: String (scalar)
        [JsonProperty("nameSearch")]
        public System.String? NameSearch { get; set; }

        //      C# -> List<System.String>? Names
        // GraphQL -> names: [String!] (scalar)
        [JsonProperty("names")]
        public List<System.String>? Names { get; set; }

        //      C# -> List<AgentCloudAuthorizationStatus>? Statuses
        // GraphQL -> statuses: [AgentCloudAuthorizationStatus!] (enum)
        [JsonProperty("statuses")]
        public List<AgentCloudAuthorizationStatus>? Statuses { get; set; }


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

    } // class AgentCloudAgentFilter
    #endregion

} // namespace RubrikSecurityCloud.Types