// AwsNativeEc2InstancePropertiesInput.cs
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
    #region AwsNativeEc2InstancePropertiesInput

    public class AwsNativeEc2InstancePropertiesInput: IInput
    {
        #region members

        //      C# -> Ec2HttpTokensState? ImdsHttpTokens
        // GraphQL -> imdsHttpTokens: Ec2HttpTokensState (enum)
        [JsonProperty("imdsHttpTokens")]
        public Ec2HttpTokensState? ImdsHttpTokens { get; set; }

        //      C# -> Ec2InstanceMetadataEndpointState? ImdsHttpEndpoint
        // GraphQL -> imdsHttpEndpoint: Ec2InstanceMetadataEndpointState (enum)
        [JsonProperty("imdsHttpEndpoint")]
        public Ec2InstanceMetadataEndpointState? ImdsHttpEndpoint { get; set; }

        //      C# -> System.Int32? ImdsHttpPutResponseHopLimit
        // GraphQL -> imdsHttpPutResponseHopLimit: Int (scalar)
        [JsonProperty("imdsHttpPutResponseHopLimit")]
        public System.Int32? ImdsHttpPutResponseHopLimit { get; set; }

        //      C# -> Ec2InstanceMetadataTagsState? ImdsInstanceMetadataTags
        // GraphQL -> imdsInstanceMetadataTags: Ec2InstanceMetadataTagsState (enum)
        [JsonProperty("imdsInstanceMetadataTags")]
        public Ec2InstanceMetadataTagsState? ImdsInstanceMetadataTags { get; set; }

        //      C# -> System.Boolean? TerminationProtection
        // GraphQL -> terminationProtection: Boolean (scalar)
        [JsonProperty("terminationProtection")]
        public System.Boolean? TerminationProtection { get; set; }

        //      C# -> System.Boolean? DetailedMonitoring
        // GraphQL -> detailedMonitoring: Boolean (scalar)
        [JsonProperty("detailedMonitoring")]
        public System.Boolean? DetailedMonitoring { get; set; }

        //      C# -> List<AwsNativeEc2VolumePropertiesInput>? Volumes
        // GraphQL -> volumes: [AwsNativeEc2VolumePropertiesInput!] (input)
        [JsonProperty("volumes")]
        public List<AwsNativeEc2VolumePropertiesInput>? Volumes { get; set; }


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

    } // class AwsNativeEc2InstancePropertiesInput
    #endregion

} // namespace RubrikSecurityCloud.Types