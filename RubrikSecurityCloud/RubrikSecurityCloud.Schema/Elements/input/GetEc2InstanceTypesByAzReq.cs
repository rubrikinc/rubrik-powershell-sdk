// GetEc2InstanceTypesByAzReq.cs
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
    #region GetEc2InstanceTypesByAzReq

    public class GetEc2InstanceTypesByAzReq: IInput
    {
        #region members

        //      C# -> System.String? AwsAccountRubrikId
        // GraphQL -> awsAccountRubrikId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("awsAccountRubrikId")]
        public System.String? AwsAccountRubrikId { get; set; }

        //      C# -> AwsNativeRegion? Region
        // GraphQL -> region: AwsNativeRegion! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("region")]
        public AwsNativeRegion? Region { get; set; }

        //      C# -> List<System.String>? AvailabilityZones
        // GraphQL -> availabilityZones: [String!]! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("availabilityZones")]
        public List<System.String>? AvailabilityZones { get; set; }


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

    } // class GetEc2InstanceTypesByAzReq
    #endregion

} // namespace RubrikSecurityCloud.Types