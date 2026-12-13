// GcpNativeExportCloudSqlInstanceInput.cs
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
    #region GcpNativeExportCloudSqlInstanceInput

    public class GcpNativeExportCloudSqlInstanceInput: IInput
    {
        #region members

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> System.Boolean? ShouldCopyLabels
        // GraphQL -> shouldCopyLabels: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("shouldCopyLabels")]
        public System.Boolean? ShouldCopyLabels { get; set; }

        //      C# -> System.Boolean? ShouldAddRubrikLabels
        // GraphQL -> shouldAddRubrikLabels: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("shouldAddRubrikLabels")]
        public System.Boolean? ShouldAddRubrikLabels { get; set; }

        //      C# -> System.String? TargetGcpProjectRubrikId
        // GraphQL -> targetGcpProjectRubrikId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("targetGcpProjectRubrikId")]
        public System.String? TargetGcpProjectRubrikId { get; set; }

        //      C# -> System.String? TargetInstanceName
        // GraphQL -> targetInstanceName: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("targetInstanceName")]
        public System.String? TargetInstanceName { get; set; }

        //      C# -> GcpCloudAccountRegion? TargetRegion
        // GraphQL -> targetRegion: GcpCloudAccountRegion! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("targetRegion")]
        public GcpCloudAccountRegion? TargetRegion { get; set; }

        //      C# -> System.String? TargetInstanceTier
        // GraphQL -> targetInstanceTier: String (scalar)
        [JsonProperty("targetInstanceTier")]
        public System.String? TargetInstanceTier { get; set; }

        //      C# -> System.Int32? TargetInstanceStorageSize
        // GraphQL -> targetInstanceStorageSize: Int (scalar)
        [JsonProperty("targetInstanceStorageSize")]
        public System.Int32? TargetInstanceStorageSize { get; set; }

        //      C# -> GcpCloudSqlEdition? TargetEdition
        // GraphQL -> targetEdition: GcpCloudSqlEdition (enum)
        [JsonProperty("targetEdition")]
        public GcpCloudSqlEdition? TargetEdition { get; set; }

        //      C# -> System.String? TargetDatabaseVersion
        // GraphQL -> targetDatabaseVersion: String (scalar)
        [JsonProperty("targetDatabaseVersion")]
        public System.String? TargetDatabaseVersion { get; set; }

        //      C# -> GcpRecoveryEncryptionKeyConfig? EncryptionKey
        // GraphQL -> encryptionKey: GcpRecoveryEncryptionKeyConfig (input)
        [JsonProperty("encryptionKey")]
        public GcpRecoveryEncryptionKeyConfig? EncryptionKey { get; set; }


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

    } // class GcpNativeExportCloudSqlInstanceInput
    #endregion

} // namespace RubrikSecurityCloud.Types