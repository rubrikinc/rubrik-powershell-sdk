// OktaPolicyFilterType.cs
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
    #region OktaPolicyFilterType

    public class OktaPolicyFilterType: IInput
    {
        #region members

        //      C# -> OktaPolicyIdFilter? IdFilter
        // GraphQL -> idFilter: OktaPolicyIdFilter (input)
        [JsonProperty("idFilter")]
        public OktaPolicyIdFilter? IdFilter { get; set; }

        //      C# -> OktaSearchFilter? SearchFilter
        // GraphQL -> searchFilter: OktaSearchFilter (input)
        [JsonProperty("searchFilter")]
        public OktaSearchFilter? SearchFilter { get; set; }

        //      C# -> OktaPolicyTypeFilter? TypeFilter
        // GraphQL -> typeFilter: OktaPolicyTypeFilter (input)
        [JsonProperty("typeFilter")]
        public OktaPolicyTypeFilter? TypeFilter { get; set; }

        //      C# -> OktaPolicyStatusFilter? StatusFilter
        // GraphQL -> statusFilter: OktaPolicyStatusFilter (input)
        [JsonProperty("statusFilter")]
        public OktaPolicyStatusFilter? StatusFilter { get; set; }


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

    } // class OktaPolicyFilterType
    #endregion

} // namespace RubrikSecurityCloud.Types