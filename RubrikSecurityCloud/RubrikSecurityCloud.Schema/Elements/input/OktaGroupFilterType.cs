// OktaGroupFilterType.cs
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
    #region OktaGroupFilterType

    public class OktaGroupFilterType: IInput
    {
        #region members

        //      C# -> OktaGroupIdFilter? IdFilter
        // GraphQL -> idFilter: OktaGroupIdFilter (input)
        [JsonProperty("idFilter")]
        public OktaGroupIdFilter? IdFilter { get; set; }

        //      C# -> OktaSearchFilter? SearchFilter
        // GraphQL -> searchFilter: OktaSearchFilter (input)
        [JsonProperty("searchFilter")]
        public OktaSearchFilter? SearchFilter { get; set; }

        //      C# -> OktaGroupTypeFilter? TypeFilter
        // GraphQL -> typeFilter: OktaGroupTypeFilter (input)
        [JsonProperty("typeFilter")]
        public OktaGroupTypeFilter? TypeFilter { get; set; }

        //      C# -> OktaGroupIdentityProviderFilter? IdentityProviderFilter
        // GraphQL -> identityProviderFilter: OktaGroupIdentityProviderFilter (input)
        [JsonProperty("identityProviderFilter")]
        public OktaGroupIdentityProviderFilter? IdentityProviderFilter { get; set; }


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

    } // class OktaGroupFilterType
    #endregion

} // namespace RubrikSecurityCloud.Types