// KmsConnectionValidationInput.cs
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
    #region KmsConnectionValidationInput

    public class KmsConnectionValidationInput: IInput
    {
        #region members

        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: String (scalar)
        [JsonProperty("kmsKeyVaultId")]
        public System.String? KmsKeyVaultId { get; set; }

        //      C# -> DirectAzureKeyVaultDetails? DirectAzureKeyVault
        // GraphQL -> directAzureKeyVault: DirectAzureKeyVaultDetails (input)
        [JsonProperty("directAzureKeyVault")]
        public DirectAzureKeyVaultDetails? DirectAzureKeyVault { get; set; }

        //      C# -> SecureAuthAzureKeyVaultDetails? SecureAuthAzureKeyVault
        // GraphQL -> secureAuthAzureKeyVault: SecureAuthAzureKeyVaultDetails (input)
        [JsonProperty("secureAuthAzureKeyVault")]
        public SecureAuthAzureKeyVaultDetails? SecureAuthAzureKeyVault { get; set; }

        //      C# -> CloudAccountAzureKeyVaultDetails? CloudAccountAzureKeyVault
        // GraphQL -> cloudAccountAzureKeyVault: CloudAccountAzureKeyVaultDetails (input)
        [JsonProperty("cloudAccountAzureKeyVault")]
        public CloudAccountAzureKeyVaultDetails? CloudAccountAzureKeyVault { get; set; }

        //      C# -> CloudAccountGcpKmsDetails? GcpKmsCloudAccount
        // GraphQL -> gcpKmsCloudAccount: CloudAccountGcpKmsDetails (input)
        [JsonProperty("gcpKmsCloudAccount")]
        public CloudAccountGcpKmsDetails? GcpKmsCloudAccount { get; set; }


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

    } // class KmsConnectionValidationInput
    #endregion

} // namespace RubrikSecurityCloud.Types