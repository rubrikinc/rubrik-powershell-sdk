// AgentCloudPolicyFilter.cs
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
    #region AgentCloudPolicyFilter

    public class AgentCloudPolicyFilter: IInput
    {
        #region members

        //      C# -> List<System.String>? Ids
        // GraphQL -> ids: [UUID!] (scalar)
        [JsonProperty("ids")]
        public List<System.String>? Ids { get; set; }

        //      C# -> List<AgentCloudPolicyStatus>? Statuses
        // GraphQL -> statuses: [AgentCloudPolicyStatus!] (enum)
        [JsonProperty("statuses")]
        public List<AgentCloudPolicyStatus>? Statuses { get; set; }

        //      C# -> List<AgentCloudPolicyEnforcementType>? EnforcementTypes
        // GraphQL -> enforcementTypes: [AgentCloudPolicyEnforcementType!] (enum)
        [JsonProperty("enforcementTypes")]
        public List<AgentCloudPolicyEnforcementType>? EnforcementTypes { get; set; }

        //      C# -> List<AgentCloudPolicySeverity>? Severities
        // GraphQL -> severities: [AgentCloudPolicySeverity!] (enum)
        [JsonProperty("severities")]
        public List<AgentCloudPolicySeverity>? Severities { get; set; }

        //      C# -> List<AgentCloudPolicySource>? Sources
        // GraphQL -> sources: [AgentCloudPolicySource!] (enum)
        [JsonProperty("sources")]
        public List<AgentCloudPolicySource>? Sources { get; set; }

        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!] (scalar)
        [JsonProperty("categories")]
        public List<System.String>? Categories { get; set; }

        //      C# -> List<System.String>? FrameworkNames
        // GraphQL -> frameworkNames: [String!] (scalar)
        [JsonProperty("frameworkNames")]
        public List<System.String>? FrameworkNames { get; set; }

        //      C# -> List<System.String>? PackIds
        // GraphQL -> packIds: [UUID!] (scalar)
        [JsonProperty("packIds")]
        public List<System.String>? PackIds { get; set; }

        //      C# -> System.String? NameSearch
        // GraphQL -> nameSearch: String (scalar)
        [JsonProperty("nameSearch")]
        public System.String? NameSearch { get; set; }

        //      C# -> List<System.String>? Names
        // GraphQL -> names: [String!] (scalar)
        [JsonProperty("names")]
        public List<System.String>? Names { get; set; }

        //      C# -> List<AgentCloudPolicyPackSubscription>? Subscriptions
        // GraphQL -> subscriptions: [AgentCloudPolicyPackSubscription!] (enum)
        [JsonProperty("subscriptions")]
        public List<AgentCloudPolicyPackSubscription>? Subscriptions { get; set; }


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

    } // class AgentCloudPolicyFilter
    #endregion

} // namespace RubrikSecurityCloud.Types