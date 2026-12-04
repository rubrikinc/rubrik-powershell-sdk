// AgentCloudPolicyPackFilter.cs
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
    #region AgentCloudPolicyPackFilter

    public class AgentCloudPolicyPackFilter: IInput
    {
        #region members

        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!] (scalar)
        [JsonProperty("categories")]
        public List<System.String>? Categories { get; set; }

        //      C# -> List<AgentCloudPolicyPackSubscription>? Subscriptions
        // GraphQL -> subscriptions: [AgentCloudPolicyPackSubscription!] (enum)
        [JsonProperty("subscriptions")]
        public List<AgentCloudPolicyPackSubscription>? Subscriptions { get; set; }

        //      C# -> List<System.String>? Ids
        // GraphQL -> ids: [UUID!] (scalar)
        [JsonProperty("ids")]
        public List<System.String>? Ids { get; set; }

        //      C# -> List<System.String>? Names
        // GraphQL -> names: [String!] (scalar)
        [JsonProperty("names")]
        public List<System.String>? Names { get; set; }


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

    } // class AgentCloudPolicyPackFilter
    #endregion

} // namespace RubrikSecurityCloud.Types