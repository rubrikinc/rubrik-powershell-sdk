// DnsDelegationConfigInput.cs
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
    #region DnsDelegationConfigInput

    public class DnsDelegationConfigInput: IInput
    {
        #region members

        //      C# -> System.String? NameserverStaticIp
        // GraphQL -> nameserverStaticIp: String (scalar)
        [JsonProperty("nameserverStaticIp")]
        public System.String? NameserverStaticIp { get; set; }

        //      C# -> System.String? NameserverFqdn
        // GraphQL -> nameserverFqdn: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("nameserverFqdn")]
        public System.String? NameserverFqdn { get; set; }

        //      C# -> System.String? ZoneName
        // GraphQL -> zoneName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("zoneName")]
        public System.String? ZoneName { get; set; }

        //      C# -> System.String? NameserverIp
        // GraphQL -> nameserverIp: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("nameserverIp")]
        public System.String? NameserverIp { get; set; }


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

    } // class DnsDelegationConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types