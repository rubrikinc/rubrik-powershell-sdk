// StartActiveDirectorySnapshotComparisonInput.cs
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
    #region StartActiveDirectorySnapshotComparisonInput

    public class StartActiveDirectorySnapshotComparisonInput: IInput
    {
        #region members

        //      C# -> ActiveDirectoryComparisonSnapshotInput? Source
        // GraphQL -> source: ActiveDirectoryComparisonSnapshotInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("source")]
        public ActiveDirectoryComparisonSnapshotInput? Source { get; set; }

        //      C# -> ActiveDirectoryComparisonSnapshotInput? Target
        // GraphQL -> target: ActiveDirectoryComparisonSnapshotInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("target")]
        public ActiveDirectoryComparisonSnapshotInput? Target { get; set; }

        //      C# -> List<System.String>? WhiteListAttribute
        // GraphQL -> whiteListAttribute: [String!] (scalar)
        [JsonProperty("whiteListAttribute")]
        public List<System.String>? WhiteListAttribute { get; set; }

        //      C# -> List<System.String>? BlackListAttribute
        // GraphQL -> blackListAttribute: [String!] (scalar)
        [JsonProperty("blackListAttribute")]
        public List<System.String>? BlackListAttribute { get; set; }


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

    } // class StartActiveDirectorySnapshotComparisonInput
    #endregion

} // namespace RubrikSecurityCloud.Types