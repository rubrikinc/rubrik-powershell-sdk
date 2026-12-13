// AgentCloudPolicyScopeInput.cs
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
    #region AgentCloudPolicyScopeInput

    public class AgentCloudPolicyScopeInput: IInput
    {
        #region members

        //      C# -> AgentCloudAgentScopeTargetInput? Agents
        // GraphQL -> agents: AgentCloudAgentScopeTargetInput (input)
        [JsonProperty("agents")]
        public AgentCloudAgentScopeTargetInput? Agents { get; set; }

        //      C# -> AgentCloudToolScopeTargetInput? Tools
        // GraphQL -> tools: AgentCloudToolScopeTargetInput (input)
        [JsonProperty("tools")]
        public AgentCloudToolScopeTargetInput? Tools { get; set; }

        //      C# -> AgentCloudConnectionScopeTargetInput? Connections
        // GraphQL -> connections: AgentCloudConnectionScopeTargetInput (input)
        [JsonProperty("connections")]
        public AgentCloudConnectionScopeTargetInput? Connections { get; set; }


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

    } // class AgentCloudPolicyScopeInput
    #endregion

} // namespace RubrikSecurityCloud.Types