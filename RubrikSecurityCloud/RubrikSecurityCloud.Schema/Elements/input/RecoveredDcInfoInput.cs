// RecoveredDcInfoInput.cs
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
    #region RecoveredDcInfoInput

    public class RecoveredDcInfoInput: IInput
    {
        #region members

        //      C# -> System.String? Fqdn
        // GraphQL -> fqdn: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("fqdn")]
        public System.String? Fqdn { get; set; }

        //      C# -> System.String? DomainSid
        // GraphQL -> domainSid: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("domainSid")]
        public System.String? DomainSid { get; set; }

        //      C# -> System.String? DcIp
        // GraphQL -> dcIp: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("dcIp")]
        public System.String? DcIp { get; set; }

        //      C# -> System.String? PostRestoreHostIp
        // GraphQL -> postRestoreHostIp: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("postRestoreHostIp")]
        public System.String? PostRestoreHostIp { get; set; }

        //      C# -> System.String? DomainName
        // GraphQL -> domainName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("domainName")]
        public System.String? DomainName { get; set; }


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

    } // class RecoveredDcInfoInput
    #endregion

} // namespace RubrikSecurityCloud.Types