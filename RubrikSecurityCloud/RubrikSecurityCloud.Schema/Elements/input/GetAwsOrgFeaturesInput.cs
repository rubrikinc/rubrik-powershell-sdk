// GetAwsOrgFeaturesInput.cs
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
    #region GetAwsOrgFeaturesInput

    public class GetAwsOrgFeaturesInput: IInput
    {
        #region members

        //      C# -> System.String? OrgId
        // GraphQL -> orgId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("orgId")]
        public System.String? OrgId { get; set; }

        //      C# -> System.Boolean? IsMigrationFlow
        // GraphQL -> isMigrationFlow: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("isMigrationFlow")]
        public System.Boolean? IsMigrationFlow { get; set; }

        //      C# -> List<CloudAccountFeature>? NewFeatures
        // GraphQL -> newFeatures: [CloudAccountFeature!] (enum)
        [JsonProperty("newFeatures")]
        public List<CloudAccountFeature>? NewFeatures { get; set; }

        //      C# -> List<CloudAccountFeature>? ToBeDeletedFeatures
        // GraphQL -> toBeDeletedFeatures: [CloudAccountFeature!] (enum)
        [JsonProperty("toBeDeletedFeatures")]
        public List<CloudAccountFeature>? ToBeDeletedFeatures { get; set; }

        //      C# -> List<AwsCloudAccountInput>? AwsCloudAccounts
        // GraphQL -> awsCloudAccounts: [AwsCloudAccountInput!] (input)
        [JsonProperty("awsCloudAccounts")]
        public List<AwsCloudAccountInput>? AwsCloudAccounts { get; set; }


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

    } // class GetAwsOrgFeaturesInput
    #endregion

} // namespace RubrikSecurityCloud.Types