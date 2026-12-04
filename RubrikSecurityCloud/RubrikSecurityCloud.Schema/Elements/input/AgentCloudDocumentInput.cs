// AgentCloudDocumentInput.cs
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
    #region AgentCloudDocumentInput

    public class AgentCloudDocumentInput: IInput
    {
        #region members

        //      C# -> System.String? Content
        // GraphQL -> content: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("content")]
        public System.String? Content { get; set; }

        //      C# -> AgentCloudDocumentContentType? ContentType
        // GraphQL -> contentType: AgentCloudDocumentContentType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("contentType")]
        public AgentCloudDocumentContentType? ContentType { get; set; }

        //      C# -> System.String? Filename
        // GraphQL -> filename: String (scalar)
        [JsonProperty("filename")]
        public System.String? Filename { get; set; }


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

    } // class AgentCloudDocumentInput
    #endregion

} // namespace RubrikSecurityCloud.Types