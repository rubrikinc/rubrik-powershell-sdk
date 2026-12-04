// PromoteHostConfigInput.cs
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
    #region PromoteHostConfigInput

    public class PromoteHostConfigInput: IInput
    {
        #region members

        //      C# -> System.String? DsrmModeAdminPassword
        // GraphQL -> dsrmModeAdminPassword: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("dsrmModeAdminPassword")]
        public System.String? DsrmModeAdminPassword { get; set; }

        //      C# -> System.String? ReplicationSourceDcFqdn
        // GraphQL -> replicationSourceDcFqdn: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("replicationSourceDcFqdn")]
        public System.String? ReplicationSourceDcFqdn { get; set; }

        //      C# -> List<System.String>? ClientDnsStaticIps
        // GraphQL -> clientDnsStaticIps: [String!] (scalar)
        [JsonProperty("clientDnsStaticIps")]
        public List<System.String>? ClientDnsStaticIps { get; set; }

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: String (scalar)
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> System.String? DcStaticIps
        // GraphQL -> dcStaticIps: String (scalar)
        [JsonProperty("dcStaticIps")]
        public System.String? DcStaticIps { get; set; }

        //      C# -> System.String? DcIp
        // GraphQL -> dcIp: String (scalar)
        [JsonProperty("dcIp")]
        public System.String? DcIp { get; set; }

        //      C# -> List<System.String>? ClientDnsIps
        // GraphQL -> clientDnsIps: [String!] (scalar)
        [JsonProperty("clientDnsIps")]
        public List<System.String>? ClientDnsIps { get; set; }

        //      C# -> System.String? Password
        // GraphQL -> password: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("password")]
        public System.String? Password { get; set; }

        //      C# -> System.String? HostId
        // GraphQL -> hostId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("hostId")]
        public System.String? HostId { get; set; }

        //      C# -> System.String? DomainName
        // GraphQL -> domainName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("domainName")]
        public System.String? DomainName { get; set; }

        //      C# -> System.String? Username
        // GraphQL -> username: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("username")]
        public System.String? Username { get; set; }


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

    } // class PromoteHostConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types