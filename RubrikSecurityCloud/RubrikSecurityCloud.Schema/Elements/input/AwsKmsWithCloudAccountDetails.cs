// AwsKmsWithCloudAccountDetails.cs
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
    #region AwsKmsWithCloudAccountDetails

    public class AwsKmsWithCloudAccountDetails: IInput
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

        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("cloudAccountId")]
        public System.String? CloudAccountId { get; set; }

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

    } // class AwsKmsWithCloudAccountDetails
    #endregion

} // namespace RubrikSecurityCloud.Types