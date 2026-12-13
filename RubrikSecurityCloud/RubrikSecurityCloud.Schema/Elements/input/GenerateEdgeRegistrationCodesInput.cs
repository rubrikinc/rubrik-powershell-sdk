// GenerateEdgeRegistrationCodesInput.cs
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
    #region GenerateEdgeRegistrationCodesInput

    public class GenerateEdgeRegistrationCodesInput: IInput
    {
        #region members

        //      C# -> System.Int32? NumberOfEdges
        // GraphQL -> numberOfEdges: Int! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("numberOfEdges")]
        public System.Int32? NumberOfEdges { get; set; }

        //      C# -> System.String? CdmOvaLink
        // GraphQL -> cdmOvaLink: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("cdmOvaLink")]
        public System.String? CdmOvaLink { get; set; }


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

    } // class GenerateEdgeRegistrationCodesInput
    #endregion

} // namespace RubrikSecurityCloud.Types