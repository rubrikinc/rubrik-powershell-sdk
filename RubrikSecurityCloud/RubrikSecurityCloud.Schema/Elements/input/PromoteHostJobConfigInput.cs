// PromoteHostJobConfigInput.cs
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
    #region PromoteHostJobConfigInput

    public class PromoteHostJobConfigInput: IInput
    {
        #region members

        //      C# -> System.String? DomainId
        // GraphQL -> domainId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("domainId")]
        public System.String? DomainId { get; set; }

        //      C# -> PromoteHostConfigInput? CdmJobConfig
        // GraphQL -> cdmJobConfig: PromoteHostConfigInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("cdmJobConfig")]
        public PromoteHostConfigInput? CdmJobConfig { get; set; }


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

    } // class PromoteHostJobConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types