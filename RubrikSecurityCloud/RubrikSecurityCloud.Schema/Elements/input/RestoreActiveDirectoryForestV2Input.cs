// RestoreActiveDirectoryForestV2Input.cs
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
    #region RestoreActiveDirectoryForestV2Input

    public class RestoreActiveDirectoryForestV2Input: IInput
    {
        #region members

        //      C# -> ForestRecoveryGlobalConfig? ForestConfig
        // GraphQL -> forestConfig: ForestRecoveryGlobalConfig! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("forestConfig")]
        public ForestRecoveryGlobalConfig? ForestConfig { get; set; }

        //      C# -> List<DomainRecoveryInput>? DomainConfigs
        // GraphQL -> domainConfigs: [DomainRecoveryInput!]! (input)
        [Required]
        [JsonRequired]
        [JsonProperty("domainConfigs")]
        public List<DomainRecoveryInput>? DomainConfigs { get; set; }

        //      C# -> List<SnapshotDownloadInput>? DownloadConfigs
        // GraphQL -> downloadConfigs: [SnapshotDownloadInput!] (input)
        [JsonProperty("downloadConfigs")]
        public List<SnapshotDownloadInput>? DownloadConfigs { get; set; }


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

    } // class RestoreActiveDirectoryForestV2Input
    #endregion

} // namespace RubrikSecurityCloud.Types