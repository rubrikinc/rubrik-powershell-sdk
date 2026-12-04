// UpdateCertificateAuthoritySettingsInput.cs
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
    #region UpdateCertificateAuthoritySettingsInput

    public class UpdateCertificateAuthoritySettingsInput: IInput
    {
        #region members

        //      C# -> System.Int32? IssuedCertificateLifetimeInDays
        // GraphQL -> issuedCertificateLifetimeInDays: Int (scalar)
        [JsonProperty("issuedCertificateLifetimeInDays")]
        public System.Int32? IssuedCertificateLifetimeInDays { get; set; }

        //      C# -> System.Int32? RenewBeforeExpirationInDays
        // GraphQL -> renewBeforeExpirationInDays: Int (scalar)
        [JsonProperty("renewBeforeExpirationInDays")]
        public System.Int32? RenewBeforeExpirationInDays { get; set; }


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

    } // class UpdateCertificateAuthoritySettingsInput
    #endregion

} // namespace RubrikSecurityCloud.Types