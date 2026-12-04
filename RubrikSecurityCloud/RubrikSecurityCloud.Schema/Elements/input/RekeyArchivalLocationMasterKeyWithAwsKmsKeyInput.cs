// RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput.cs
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
    #region RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput

    public class RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput: IInput
    {
        #region members

        //      C# -> System.String? LocationId
        // GraphQL -> locationId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("locationId")]
        public System.String? LocationId { get; set; }

        //      C# -> System.String? ExistingRsaKey
        // GraphQL -> existingRsaKey: String (scalar)
        [JsonProperty("existingRsaKey")]
        public System.String? ExistingRsaKey { get; set; }

        //      C# -> AwsKmsKeyIdentifierInput? NewAwsKmsKeyIdentifier
        // GraphQL -> newAwsKmsKeyIdentifier: AwsKmsKeyIdentifierInput! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("newAwsKmsKeyIdentifier")]
        public AwsKmsKeyIdentifierInput? NewAwsKmsKeyIdentifier { get; set; }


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

    } // class RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput
    #endregion

} // namespace RubrikSecurityCloud.Types