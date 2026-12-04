// StorageArrayV1UpdateDefinitionInput.cs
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
    #region StorageArrayV1UpdateDefinitionInput

    public class StorageArrayV1UpdateDefinitionInput: IInput
    {
        #region members

        //      C# -> System.String? ApiToken
        // GraphQL -> apiToken: String (scalar)
        [JsonProperty("apiToken")]
        public System.String? ApiToken { get; set; }

        //      C# -> System.Boolean? IsVolumeProtectionEnabled
        // GraphQL -> isVolumeProtectionEnabled: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("isVolumeProtectionEnabled")]
        public System.Boolean? IsVolumeProtectionEnabled { get; set; }

        //      C# -> StorageArrayType? ArrayType
        // GraphQL -> arrayType: StorageArrayType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("arrayType")]
        public StorageArrayType? ArrayType { get; set; }

        //      C# -> System.String? CaCerts
        // GraphQL -> caCerts: String (scalar)
        [JsonProperty("caCerts")]
        public System.String? CaCerts { get; set; }

        //      C# -> System.String? CertificateId
        // GraphQL -> certificateId: String (scalar)
        [JsonProperty("certificateId")]
        public System.String? CertificateId { get; set; }

        //      C# -> StorageArrayCertificateSource? CertificateSource
        // GraphQL -> certificateSource: StorageArrayCertificateSource (enum)
        [JsonProperty("certificateSource")]
        public StorageArrayCertificateSource? CertificateSource { get; set; }

        //      C# -> System.Boolean? IsIrisdbProtectionEnabled
        // GraphQL -> isIrisdbProtectionEnabled: Boolean (scalar)
        [JsonProperty("isIrisdbProtectionEnabled")]
        public System.Boolean? IsIrisdbProtectionEnabled { get; set; }

        //      C# -> System.Boolean? IsSnapshotOffloadingEnabled
        // GraphQL -> isSnapshotOffloadingEnabled: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("isSnapshotOffloadingEnabled")]
        public System.Boolean? IsSnapshotOffloadingEnabled { get; set; }

        //      C# -> System.String? Password
        // GraphQL -> password: String (scalar)
        [JsonProperty("password")]
        public System.String? Password { get; set; }

        //      C# -> System.String? Hostname
        // GraphQL -> hostname: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("hostname")]
        public System.String? Hostname { get; set; }

        //      C# -> System.String? Username
        // GraphQL -> username: String (scalar)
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

    } // class StorageArrayV1UpdateDefinitionInput
    #endregion

} // namespace RubrikSecurityCloud.Types