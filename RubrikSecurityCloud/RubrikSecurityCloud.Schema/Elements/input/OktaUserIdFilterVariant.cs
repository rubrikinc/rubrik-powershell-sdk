// OktaUserIdFilterVariant.cs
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
    #region OktaUserIdFilterVariant

    public class OktaUserIdFilterVariant: IInput
    {
        #region members

        //      C# -> OktaUserDirectIdFilter? DirectFilter
        // GraphQL -> directFilter: OktaUserDirectIdFilter (input)
        [JsonProperty("directFilter")]
        public OktaUserDirectIdFilter? DirectFilter { get; set; }

        //      C# -> OktaUserPolicyIdFilter? PolicyFilter
        // GraphQL -> policyFilter: OktaUserPolicyIdFilter (input)
        [JsonProperty("policyFilter")]
        public OktaUserPolicyIdFilter? PolicyFilter { get; set; }

        //      C# -> OktaUserAuthServerPolicyRuleIdFilter? AuthServerPolicyRuleIdFilter
        // GraphQL -> authServerPolicyRuleIdFilter: OktaUserAuthServerPolicyRuleIdFilter (input)
        [JsonProperty("authServerPolicyRuleIdFilter")]
        public OktaUserAuthServerPolicyRuleIdFilter? AuthServerPolicyRuleIdFilter { get; set; }

        //      C# -> OktaUserGroupRuleIdFilter? GroupRuleIdFilter
        // GraphQL -> groupRuleIdFilter: OktaUserGroupRuleIdFilter (input)
        [JsonProperty("groupRuleIdFilter")]
        public OktaUserGroupRuleIdFilter? GroupRuleIdFilter { get; set; }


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

    } // class OktaUserIdFilterVariant
    #endregion

} // namespace RubrikSecurityCloud.Types