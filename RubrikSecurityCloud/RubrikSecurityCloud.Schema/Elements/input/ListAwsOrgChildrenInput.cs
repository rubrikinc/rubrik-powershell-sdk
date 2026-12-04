// ListAwsOrgChildrenInput.cs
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
    #region ListAwsOrgChildrenInput

    public class ListAwsOrgChildrenInput: IInput
    {
        #region members

        //      C# -> System.String? OrgUuid
        // GraphQL -> orgUUID: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("orgUUID")]
        public System.String? OrgUuid { get; set; }

        //      C# -> System.String? IdPath
        // GraphQL -> idPath: String (scalar)
        [JsonProperty("idPath")]
        public System.String? IdPath { get; set; }

        //      C# -> System.String? DisplayPath
        // GraphQL -> displayPath: String (scalar)
        [JsonProperty("displayPath")]
        public System.String? DisplayPath { get; set; }

        //      C# -> System.String? SearchPrefix
        // GraphQL -> searchPrefix: String (scalar)
        [JsonProperty("searchPrefix")]
        public System.String? SearchPrefix { get; set; }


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

    } // class ListAwsOrgChildrenInput
    #endregion

} // namespace RubrikSecurityCloud.Types