// CloudAccountAzureKeyVaultDetails.cs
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
    #region CloudAccountAzureKeyVaultDetails

    public class CloudAccountAzureKeyVaultDetails: IInput
    {
        #region members

        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("cloudAccountId")]
        public System.String? CloudAccountId { get; set; }

        //      C# -> System.String? VaultName
        // GraphQL -> vaultName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("vaultName")]
        public System.String? VaultName { get; set; }

        //      C# -> System.Boolean? IsRscConnectivityRestricted
        // GraphQL -> isRscConnectivityRestricted: Boolean (scalar)
        [JsonProperty("isRscConnectivityRestricted")]
        public System.Boolean? IsRscConnectivityRestricted { get; set; }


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

    } // class CloudAccountAzureKeyVaultDetails
    #endregion

} // namespace RubrikSecurityCloud.Types