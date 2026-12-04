// GcpNativeRestoreBigQueryDatasetInput.cs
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
    #region GcpNativeRestoreBigQueryDatasetInput

    public class GcpNativeRestoreBigQueryDatasetInput: IInput
    {
        #region members

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: UUID (scalar)
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> System.Boolean? ShouldRestoreLabels
        // GraphQL -> shouldRestoreLabels: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("shouldRestoreLabels")]
        public System.Boolean? ShouldRestoreLabels { get; set; }

        //      C# -> System.Boolean? ShouldAddRubrikLabels
        // GraphQL -> shouldAddRubrikLabels: Boolean! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("shouldAddRubrikLabels")]
        public System.Boolean? ShouldAddRubrikLabels { get; set; }

        //      C# -> List<System.String>? TablesToBeRestored
        // GraphQL -> tablesToBeRestored: [String!]! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("tablesToBeRestored")]
        public List<System.String>? TablesToBeRestored { get; set; }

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

    } // class GcpNativeRestoreBigQueryDatasetInput
    #endregion

} // namespace RubrikSecurityCloud.Types