// OktaApplicationFilterType.cs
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
    #region OktaApplicationFilterType

    public class OktaApplicationFilterType: IInput
    {
        #region members

        //      C# -> OktaApplicationIdFilter? IdFilter
        // GraphQL -> idFilter: OktaApplicationIdFilter (input)
        [JsonProperty("idFilter")]
        public OktaApplicationIdFilter? IdFilter { get; set; }

        //      C# -> OktaSearchFilter? SearchFilter
        // GraphQL -> searchFilter: OktaSearchFilter (input)
        [JsonProperty("searchFilter")]
        public OktaSearchFilter? SearchFilter { get; set; }

        //      C# -> OktaApplicationStatusFilter? StatusFilter
        // GraphQL -> statusFilter: OktaApplicationStatusFilter (input)
        [JsonProperty("statusFilter")]
        public OktaApplicationStatusFilter? StatusFilter { get; set; }

        //      C# -> OktaPolicyTypeFilter? PolicyTypeFilter
        // GraphQL -> policyTypeFilter: OktaPolicyTypeFilter (input)
        [JsonProperty("policyTypeFilter")]
        public OktaPolicyTypeFilter? PolicyTypeFilter { get; set; }

        //      C# -> OktaApplicationAuthServerPolicyIdFilter? AuthServerPolicyIdFilter
        // GraphQL -> authServerPolicyIdFilter: OktaApplicationAuthServerPolicyIdFilter (input)
        [JsonProperty("authServerPolicyIdFilter")]
        public OktaApplicationAuthServerPolicyIdFilter? AuthServerPolicyIdFilter { get; set; }

        //      C# -> OktaApplicationIdpRoutingRuleFilter? RoutingRuleFilter
        // GraphQL -> routingRuleFilter: OktaApplicationIdpRoutingRuleFilter (input)
        [JsonProperty("routingRuleFilter")]
        public OktaApplicationIdpRoutingRuleFilter? RoutingRuleFilter { get; set; }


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

    } // class OktaApplicationFilterType
    #endregion

} // namespace RubrikSecurityCloud.Types