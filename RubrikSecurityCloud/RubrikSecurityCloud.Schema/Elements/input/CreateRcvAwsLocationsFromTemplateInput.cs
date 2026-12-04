// CreateRcvAwsLocationsFromTemplateInput.cs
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
    #region CreateRcvAwsLocationsFromTemplateInput

    public class CreateRcvAwsLocationsFromTemplateInput: IInput
    {
        #region members

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> RcsTierEnumType? Tier
        // GraphQL -> tier: RcsTierEnumType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("tier")]
        public RcsTierEnumType? Tier { get; set; }

        //      C# -> RcvRedundancy? Redundancy
        // GraphQL -> redundancy: RcvRedundancy (enum)
        [JsonProperty("redundancy")]
        public RcvRedundancy? Redundancy { get; set; }

        //      C# -> RcsRegionEnumType? Region
        // GraphQL -> region: RcsRegionEnumType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("region")]
        public RcsRegionEnumType? Region { get; set; }

        //      C# -> System.String? RsaKey
        // GraphQL -> rsaKey: String (scalar)
        [JsonProperty("rsaKey")]
        public System.String? RsaKey { get; set; }

        //      C# -> List<System.String>? ClusterUuidList
        // GraphQL -> clusterUuidList: [String!] (scalar)
        [JsonProperty("clusterUuidList")]
        public List<System.String>? ClusterUuidList { get; set; }

        //      C# -> System.Boolean? ShouldBypassProxy
        // GraphQL -> shouldBypassProxy: Boolean (scalar)
        [JsonProperty("shouldBypassProxy")]
        public System.Boolean? ShouldBypassProxy { get; set; }

        //      C# -> AwsKmsKeyIdentifierInput? AwsKmsKey
        // GraphQL -> awsKmsKey: AwsKmsKeyIdentifierInput (input)
        [JsonProperty("awsKmsKey")]
        public AwsKmsKeyIdentifierInput? AwsKmsKey { get; set; }

        //      C# -> System.Boolean? EnableSseWithCpk
        // GraphQL -> enableSseWithCpk: Boolean (scalar)
        [JsonProperty("enableSseWithCpk")]
        public System.Boolean? EnableSseWithCpk { get; set; }

        //      C# -> ProxySettingsInput? ProxySettings
        // GraphQL -> proxySettings: ProxySettingsInput (input)
        [JsonProperty("proxySettings")]
        public ProxySettingsInput? ProxySettings { get; set; }

        //      C# -> System.Boolean? ShouldBypassProxyForDatapaths
        // GraphQL -> shouldBypassProxyForDatapaths: Boolean (scalar)
        [JsonProperty("shouldBypassProxyForDatapaths")]
        public System.Boolean? ShouldBypassProxyForDatapaths { get; set; }

        //      C# -> RcvAwsPrivateConnectivityEndpointsInput? PrivateConnectivity
        // GraphQL -> privateConnectivity: RcvAwsPrivateConnectivityEndpointsInput (input)
        [JsonProperty("privateConnectivity")]
        public RcvAwsPrivateConnectivityEndpointsInput? PrivateConnectivity { get; set; }

        //      C# -> IpMappingInput? AllowList
        // GraphQL -> allowList: IpMappingInput (input)
        [JsonProperty("allowList")]
        public IpMappingInput? AllowList { get; set; }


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

    } // class CreateRcvAwsLocationsFromTemplateInput
    #endregion

} // namespace RubrikSecurityCloud.Types