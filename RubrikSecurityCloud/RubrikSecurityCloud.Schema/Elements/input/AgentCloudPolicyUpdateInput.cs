// AgentCloudPolicyUpdateInput.cs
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
    #region AgentCloudPolicyUpdateInput

    public class AgentCloudPolicyUpdateInput: IInput
    {
        #region members

        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("policyId")]
        public System.String? PolicyId { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus (enum)
        [JsonProperty("status")]
        public AgentCloudPolicyStatus? Status { get; set; }

        //      C# -> AgentCloudPolicyEnforcementType? EnforcementType
        // GraphQL -> enforcementType: AgentCloudPolicyEnforcementType (enum)
        [JsonProperty("enforcementType")]
        public AgentCloudPolicyEnforcementType? EnforcementType { get; set; }

        //      C# -> AgentCloudPolicySeverity? Severity
        // GraphQL -> severity: AgentCloudPolicySeverity (enum)
        [JsonProperty("severity")]
        public AgentCloudPolicySeverity? Severity { get; set; }

        //      C# -> AgentCloudCategoryListInput? Categories
        // GraphQL -> categories: AgentCloudCategoryListInput (input)
        [JsonProperty("categories")]
        public AgentCloudCategoryListInput? Categories { get; set; }

        //      C# -> AgentCloudNaturalLanguageRuleInput? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRuleInput (input)
        [JsonProperty("naturalLanguageRule")]
        public AgentCloudNaturalLanguageRuleInput? NaturalLanguageRule { get; set; }

        //      C# -> AgentCloudSurfaceListInput? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: AgentCloudSurfaceListInput (input)
        [JsonProperty("enforcedSurfaces")]
        public AgentCloudSurfaceListInput? EnforcedSurfaces { get; set; }

        //      C# -> AgentCloudSurfaceListInput? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: AgentCloudSurfaceListInput (input)
        [JsonProperty("monitoredSurfaces")]
        public AgentCloudSurfaceListInput? MonitoredSurfaces { get; set; }

        //      C# -> AgentCloudPolicyScopeInput? Scope
        // GraphQL -> scope: AgentCloudPolicyScopeInput (input)
        [JsonProperty("scope")]
        public AgentCloudPolicyScopeInput? Scope { get; set; }

        //      C# -> AgentCloudPolicyScopeEditInput? ScopeEdit
        // GraphQL -> scopeEdit: AgentCloudPolicyScopeEditInput (input)
        [JsonProperty("scopeEdit")]
        public AgentCloudPolicyScopeEditInput? ScopeEdit { get; set; }

        //      C# -> AgentCloudBlockMessageUpdateInput? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessageUpdateInput (input)
        [JsonProperty("blockMessage")]
        public AgentCloudBlockMessageUpdateInput? BlockMessage { get; set; }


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

    } // class AgentCloudPolicyUpdateInput
    #endregion

} // namespace RubrikSecurityCloud.Types