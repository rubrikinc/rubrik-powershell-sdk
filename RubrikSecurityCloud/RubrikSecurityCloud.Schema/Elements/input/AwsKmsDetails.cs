// AwsKmsDetails.cs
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
    #region AwsKmsDetails

    public class AwsKmsDetails: IInput
    {
        #region members

        //      C# -> System.String? InstanceName
        // GraphQL -> instanceName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("instanceName")]
        public System.String? InstanceName { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? IamRoleArn
        // GraphQL -> iamRoleArn: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("iamRoleArn")]
        public System.String? IamRoleArn { get; set; }

        //      C# -> System.String? ExternalIdOpt
        // GraphQL -> externalIdOpt: String (scalar)
        [JsonProperty("externalIdOpt")]
        public System.String? ExternalIdOpt { get; set; }

        //      C# -> System.String? AccessKey
        // GraphQL -> accessKey: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("accessKey")]
        public System.String? AccessKey { get; set; }

        //      C# -> System.String? SecretKey
        // GraphQL -> secretKey: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("secretKey")]
        public System.String? SecretKey { get; set; }

        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("region")]
        public System.String? Region { get; set; }

        //      C# -> System.String? StsRegionEndpoint
        // GraphQL -> stsRegionEndpoint: String (scalar)
        [JsonProperty("stsRegionEndpoint")]
        public System.String? StsRegionEndpoint { get; set; }

        //      C# -> System.String? KmsRegionEndpoint
        // GraphQL -> kmsRegionEndpoint: String (scalar)
        [JsonProperty("kmsRegionEndpoint")]
        public System.String? KmsRegionEndpoint { get; set; }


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

    } // class AwsKmsDetails
    #endregion

} // namespace RubrikSecurityCloud.Types