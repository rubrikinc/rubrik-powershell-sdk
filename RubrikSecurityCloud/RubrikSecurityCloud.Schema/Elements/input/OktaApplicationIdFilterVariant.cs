// OktaApplicationIdFilterVariant.cs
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
    #region OktaApplicationIdFilterVariant

    public class OktaApplicationIdFilterVariant: IInput
    {
        #region members

        //      C# -> OktaApplicationDirectIdFilter? DirectFilter
        // GraphQL -> directFilter: OktaApplicationDirectIdFilter (input)
        [JsonProperty("directFilter")]
        public OktaApplicationDirectIdFilter? DirectFilter { get; set; }

        //      C# -> OktaApplicationPolicyIdFilter? PolicyFilter
        // GraphQL -> policyFilter: OktaApplicationPolicyIdFilter (input)
        [JsonProperty("policyFilter")]
        public OktaApplicationPolicyIdFilter? PolicyFilter { get; set; }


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

    } // class OktaApplicationIdFilterVariant
    #endregion

} // namespace RubrikSecurityCloud.Types