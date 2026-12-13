// OktaAuthServerScopeFilterType.cs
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
    #region OktaAuthServerScopeFilterType

    public class OktaAuthServerScopeFilterType: IInput
    {
        #region members

        //      C# -> OktaAuthServerScopeAuthServerIdFilter? AuthServerIdFilter
        // GraphQL -> authServerIdFilter: OktaAuthServerScopeAuthServerIdFilter (input)
        [JsonProperty("authServerIdFilter")]
        public OktaAuthServerScopeAuthServerIdFilter? AuthServerIdFilter { get; set; }

        //      C# -> OktaAuthServerScopeClaimIdFilter? ClaimIdFilter
        // GraphQL -> claimIdFilter: OktaAuthServerScopeClaimIdFilter (input)
        [JsonProperty("claimIdFilter")]
        public OktaAuthServerScopeClaimIdFilter? ClaimIdFilter { get; set; }

        //      C# -> OktaAuthServerScopePolicyRuleIdFilter? PolicyRuleIdFilter
        // GraphQL -> policyRuleIdFilter: OktaAuthServerScopePolicyRuleIdFilter (input)
        [JsonProperty("policyRuleIdFilter")]
        public OktaAuthServerScopePolicyRuleIdFilter? PolicyRuleIdFilter { get; set; }

        //      C# -> OktaSearchFilter? SearchFilter
        // GraphQL -> searchFilter: OktaSearchFilter (input)
        [JsonProperty("searchFilter")]
        public OktaSearchFilter? SearchFilter { get; set; }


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

    } // class OktaAuthServerScopeFilterType
    #endregion

} // namespace RubrikSecurityCloud.Types