// GcpNativeExportBigQueryDatasetInput.cs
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
    #region GcpNativeExportBigQueryDatasetInput

    public class GcpNativeExportBigQueryDatasetInput: IInput
    {
        #region members

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: UUID (scalar)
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

        //      C# -> System.String? TargetDatasetName
        // GraphQL -> targetDatasetName: String (scalar)
        [JsonProperty("targetDatasetName")]
        public System.String? TargetDatasetName { get; set; }

        //      C# -> GcpBigQueryLocation? TargetLocation
        // GraphQL -> targetLocation: GcpBigQueryLocation (enum)
        [JsonProperty("targetLocation")]
        public GcpBigQueryLocation? TargetLocation { get; set; }

        //      C# -> List<System.String>? TablesToBeExported
        // GraphQL -> tablesToBeExported: [String!] (scalar)
        [JsonProperty("tablesToBeExported")]
        public List<System.String>? TablesToBeExported { get; set; }

        //      C# -> BigQueryRecoveryMode? RecoveryMode
        // GraphQL -> recoveryMode: BigQueryRecoveryMode! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("recoveryMode")]
        public BigQueryRecoveryMode? RecoveryMode { get; set; }

        //      C# -> System.String? SourceBigQueryDatasetRubrikId
        // GraphQL -> sourceBigQueryDatasetRubrikId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("sourceBigQueryDatasetRubrikId")]
        public System.String? SourceBigQueryDatasetRubrikId { get; set; }

        //      C# -> DateTime? RecoveryTime
        // GraphQL -> recoveryTime: DateTime (scalar)
        [JsonProperty("recoveryTime")]
        public DateTime? RecoveryTime { get; set; }

        //      C# -> GcpRecoveryEncryptionKeyConfig? EncryptionKey
        // GraphQL -> encryptionKey: GcpRecoveryEncryptionKeyConfig! (input)
        [Required]
        [JsonRequired]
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

    } // class GcpNativeExportBigQueryDatasetInput
    #endregion

} // namespace RubrikSecurityCloud.Types