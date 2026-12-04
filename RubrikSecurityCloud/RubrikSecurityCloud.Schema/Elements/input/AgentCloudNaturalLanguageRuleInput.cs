// AgentCloudNaturalLanguageRuleInput.cs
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
    #region AgentCloudNaturalLanguageRuleInput

    public class AgentCloudNaturalLanguageRuleInput: IInput
    {
        #region members

        //      C# -> System.String? Instructions
        // GraphQL -> instructions: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("instructions")]
        public System.String? Instructions { get; set; }

        //      C# -> System.String? Definitions
        // GraphQL -> definitions: String (scalar)
        [JsonProperty("definitions")]
        public System.String? Definitions { get; set; }

        //      C# -> System.String? Violates
        // GraphQL -> violates: String (scalar)
        [JsonProperty("violates")]
        public System.String? Violates { get; set; }

        //      C# -> System.String? Safe
        // GraphQL -> safe: String (scalar)
        [JsonProperty("safe")]
        public System.String? Safe { get; set; }

        //      C# -> List<AgentCloudNaturalLanguageExampleInput>? Examples
        // GraphQL -> examples: [AgentCloudNaturalLanguageExampleInput!] (input)
        [JsonProperty("examples")]
        public List<AgentCloudNaturalLanguageExampleInput>? Examples { get; set; }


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

    } // class AgentCloudNaturalLanguageRuleInput
    #endregion

} // namespace RubrikSecurityCloud.Types