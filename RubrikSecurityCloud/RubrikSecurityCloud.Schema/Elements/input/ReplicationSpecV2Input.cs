// ReplicationSpecV2Input.cs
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
    #region ReplicationSpecV2Input

    public class ReplicationSpecV2Input: IInput
    {
        #region members

        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: String (scalar)
        [JsonProperty("clusterUuid")]
        public System.String? ClusterUuid { get; set; }

        //      C# -> System.String? StorageSettingId
        // GraphQL -> storageSettingId: String (scalar)
        [JsonProperty("storageSettingId")]
        public System.String? StorageSettingId { get; set; }

        //      C# -> SlaDurationInput? RetentionDuration
        // GraphQL -> retentionDuration: SlaDurationInput (input)
        [JsonProperty("retentionDuration")]
        public SlaDurationInput? RetentionDuration { get; set; }

        //      C# -> System.String? AwsAccount
        // GraphQL -> awsAccount: String (scalar)
        [JsonProperty("awsAccount")]
        public System.String? AwsAccount { get; set; }

        //      C# -> System.String? AzureSubscription
        // GraphQL -> azureSubscription: String (scalar)
        [JsonProperty("azureSubscription")]
        public System.String? AzureSubscription { get; set; }

        //      C# -> SlaDurationInput? ReplicationLocalRetentionDuration
        // GraphQL -> replicationLocalRetentionDuration: SlaDurationInput (input)
        [JsonProperty("replicationLocalRetentionDuration")]
        public SlaDurationInput? ReplicationLocalRetentionDuration { get; set; }

        //      C# -> List<CascadingArchivalSpecInput>? CascadingArchivalSpecs
        // GraphQL -> cascadingArchivalSpecs: [CascadingArchivalSpecInput!] (input)
        [JsonProperty("cascadingArchivalSpecs")]
        public List<CascadingArchivalSpecInput>? CascadingArchivalSpecs { get; set; }

        //      C# -> List<ReplicationPairInput>? ReplicationPairs
        // GraphQL -> replicationPairs: [ReplicationPairInput!] (input)
        [JsonProperty("replicationPairs")]
        public List<ReplicationPairInput>? ReplicationPairs { get; set; }

        //      C# -> AwsNativeRegionForReplication? AwsRegion
        // GraphQL -> awsRegion: AwsNativeRegionForReplication (enum)
        [JsonProperty("awsRegion")]
        public AwsNativeRegionForReplication? AwsRegion { get; set; }

        //      C# -> AzureNativeRegionForReplication? AzureRegion
        // GraphQL -> azureRegion: AzureNativeRegionForReplication (enum)
        [JsonProperty("azureRegion")]
        public AzureNativeRegionForReplication? AzureRegion { get; set; }

        //      C# -> DatabaseLogRetentionInfo? DatabaseLogRetentionInfo
        // GraphQL -> databaseLogRetentionInfo: DatabaseLogRetentionInfo (input)
        [JsonProperty("databaseLogRetentionInfo")]
        public DatabaseLogRetentionInfo? DatabaseLogRetentionInfo { get; set; }

        //      C# -> System.String? TargetMappingId
        // GraphQL -> targetMappingId: String (scalar)
        [JsonProperty("targetMappingId")]
        public System.String? TargetMappingId { get; set; }

        //      C# -> System.Int32? CatchupWindowInDays
        // GraphQL -> catchupWindowInDays: Int (scalar)
        [JsonProperty("catchupWindowInDays")]
        public System.Int32? CatchupWindowInDays { get; set; }

        //      C# -> ReplicationCatchupBehavior? CatchupBehavior
        // GraphQL -> catchupBehavior: ReplicationCatchupBehavior (enum)
        [JsonProperty("catchupBehavior")]
        public ReplicationCatchupBehavior? CatchupBehavior { get; set; }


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

    } // class ReplicationSpecV2Input
    #endregion

} // namespace RubrikSecurityCloud.Types