// AgentCloudPolicyCreateInput.cs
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
    #region AgentCloudPolicyCreateInput

    public class AgentCloudPolicyCreateInput: IInput
    {
        #region members

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("status")]
        public AgentCloudPolicyStatus? Status { get; set; }

        //      C# -> AgentCloudPolicyEnforcementType? EnforcementType
        // GraphQL -> enforcementType: AgentCloudPolicyEnforcementType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("enforcementType")]
        public AgentCloudPolicyEnforcementType? EnforcementType { get; set; }

        //      C# -> AgentCloudPolicySeverity? Severity
        // GraphQL -> severity: AgentCloudPolicySeverity (enum)
        [JsonProperty("severity")]
        public AgentCloudPolicySeverity? Severity { get; set; }

        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!] (scalar)
        [JsonProperty("categories")]
        public List<System.String>? Categories { get; set; }

        //      C# -> AgentCloudNaturalLanguageRuleInput? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRuleInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("naturalLanguageRule")]
        public AgentCloudNaturalLanguageRuleInput? NaturalLanguageRule { get; set; }

        //      C# -> List<AgentCloudPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AgentCloudPolicySurface!] (enum)
        [JsonProperty("enforcedSurfaces")]
        public List<AgentCloudPolicySurface>? EnforcedSurfaces { get; set; }

        //      C# -> List<AgentCloudPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AgentCloudPolicySurface!] (enum)
        [JsonProperty("monitoredSurfaces")]
        public List<AgentCloudPolicySurface>? MonitoredSurfaces { get; set; }

        //      C# -> AgentCloudPolicyScopeInput? Scope
        // GraphQL -> scope: AgentCloudPolicyScopeInput (input)
        [JsonProperty("scope")]
        public AgentCloudPolicyScopeInput? Scope { get; set; }

        //      C# -> AgentCloudBlockMessageInput? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessageInput (input)
        [JsonProperty("blockMessage")]
        public AgentCloudBlockMessageInput? BlockMessage { get; set; }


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

    } // class AgentCloudPolicyCreateInput
    #endregion

} // namespace RubrikSecurityCloud.Types