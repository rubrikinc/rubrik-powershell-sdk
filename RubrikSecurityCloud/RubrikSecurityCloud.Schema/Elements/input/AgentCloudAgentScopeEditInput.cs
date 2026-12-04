// AgentCloudAgentScopeEditInput.cs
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
    #region AgentCloudAgentScopeEditInput

    public class AgentCloudAgentScopeEditInput: IInput
    {
        #region members

        //      C# -> List<System.String>? Include
        // GraphQL -> include: [UUID!] (scalar)
        [JsonProperty("include")]
        public List<System.String>? Include { get; set; }

        //      C# -> List<System.String>? Exclude
        // GraphQL -> exclude: [UUID!] (scalar)
        [JsonProperty("exclude")]
        public List<System.String>? Exclude { get; set; }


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

    } // class AgentCloudAgentScopeEditInput
    #endregion

} // namespace RubrikSecurityCloud.Types