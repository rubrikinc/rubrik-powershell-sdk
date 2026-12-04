// CreateRcvAwsReaderTargetInput.cs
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
    #region CreateRcvAwsReaderTargetInput

    public class CreateRcvAwsReaderTargetInput: IInput
    {
        #region members

        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("clusterUuid")]
        public System.String? ClusterUuid { get; set; }

        //      C# -> System.String? ReaderLocationName
        // GraphQL -> readerLocationName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("readerLocationName")]
        public System.String? ReaderLocationName { get; set; }

        //      C# -> System.String? RcvAwsArchivalLocationName
        // GraphQL -> rcvAwsArchivalLocationName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("rcvAwsArchivalLocationName")]
        public System.String? RcvAwsArchivalLocationName { get; set; }

        //      C# -> ReaderRetrievalMethod? ReaderRetrievalMethod
        // GraphQL -> readerRetrievalMethod: ReaderRetrievalMethod! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("readerRetrievalMethod")]
        public ReaderRetrievalMethod? ReaderRetrievalMethod { get; set; }

        //      C# -> List<System.String>? ArchivalDataSourceIds
        // GraphQL -> archivalDataSourceIds: [String!] (scalar)
        [JsonProperty("archivalDataSourceIds")]
        public List<System.String>? ArchivalDataSourceIds { get; set; }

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

    } // class CreateRcvAwsReaderTargetInput
    #endregion

} // namespace RubrikSecurityCloud.Types