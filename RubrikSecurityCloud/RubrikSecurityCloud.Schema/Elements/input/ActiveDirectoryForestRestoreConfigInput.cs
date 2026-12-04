// ActiveDirectoryForestRestoreConfigInput.cs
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
    #region ActiveDirectoryForestRestoreConfigInput

    public class ActiveDirectoryForestRestoreConfigInput: IInput
    {
        #region members

        //      C# -> RecoveryMethod? RecoveryMethod
        // GraphQL -> recoveryMethod: RecoveryMethod (enum)
        [JsonProperty("recoveryMethod")]
        public RecoveryMethod? RecoveryMethod { get; set; }

        //      C# -> DnsRecoveryType? ClientDnsRecoveryType
        // GraphQL -> clientDnsRecoveryType: DnsRecoveryType (enum)
        [JsonProperty("clientDnsRecoveryType")]
        public DnsRecoveryType? ClientDnsRecoveryType { get; set; }

        //      C# -> System.Boolean? ShouldRebuildGc
        // GraphQL -> shouldRebuildGc: Boolean (scalar)
        [JsonProperty("shouldRebuildGc")]
        public System.Boolean? ShouldRebuildGc { get; set; }

        //      C# -> System.String? DsrmAdminPassword
        // GraphQL -> dsrmAdminPassword: String (scalar)
        [JsonProperty("dsrmAdminPassword")]
        public System.String? DsrmAdminPassword { get; set; }

        //      C# -> List<DnsDelegationConfigInput>? DnsDelegationConfigs
        // GraphQL -> dnsDelegationConfigs: [DnsDelegationConfigInput!] (input)
        [JsonProperty("dnsDelegationConfigs")]
        public List<DnsDelegationConfigInput>? DnsDelegationConfigs { get; set; }

        //      C# -> List<System.String>? ClientDnsStaticIps
        // GraphQL -> clientDnsStaticIps: [String!] (scalar)
        [JsonProperty("clientDnsStaticIps")]
        public List<System.String>? ClientDnsStaticIps { get; set; }

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: String! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> System.Boolean? IsBmr
        // GraphQL -> isBmr: Boolean (scalar)
        [JsonProperty("isBmr")]
        public System.Boolean? IsBmr { get; set; }

        //      C# -> System.Boolean? ShouldCleanupUnrecoveredDcMetadata
        // GraphQL -> shouldCleanupUnrecoveredDcMetadata: Boolean (scalar)
        [JsonProperty("shouldCleanupUnrecoveredDcMetadata")]
        public System.Boolean? ShouldCleanupUnrecoveredDcMetadata { get; set; }

        //      C# -> System.String? TrustSecret
        // GraphQL -> trustSecret: String (scalar)
        [JsonProperty("trustSecret")]
        public System.String? TrustSecret { get; set; }

        //      C# -> List<System.String>? WinTimeServers
        // GraphQL -> winTimeServers: [String!] (scalar)
        [JsonProperty("winTimeServers")]
        public List<System.String>? WinTimeServers { get; set; }

        //      C# -> List<RecoveredDcInfoInput>? RecoveredDcInfo
        // GraphQL -> recoveredDcInfo: [RecoveredDcInfoInput!] (input)
        [JsonProperty("recoveredDcInfo")]
        public List<RecoveredDcInfoInput>? RecoveredDcInfo { get; set; }

        //      C# -> List<System.String>? ClientDnsIps
        // GraphQL -> clientDnsIps: [String!] (scalar)
        [JsonProperty("clientDnsIps")]
        public List<System.String>? ClientDnsIps { get; set; }

        //      C# -> NetworkInterfaceSetting? NetworkInterfaceSetting
        // GraphQL -> networkInterfaceSetting: NetworkInterfaceSetting (enum)
        [JsonProperty("networkInterfaceSetting")]
        public NetworkInterfaceSetting? NetworkInterfaceSetting { get; set; }

        //      C# -> List<System.String>? DcsToCleanUp
        // GraphQL -> dcsToCleanUp: [String!] (scalar)
        [JsonProperty("dcsToCleanUp")]
        public List<System.String>? DcsToCleanUp { get; set; }

        //      C# -> List<DomainControllerOperationMasterRoles>? FsmoRoles
        // GraphQL -> fsmoRoles: [DomainControllerOperationMasterRoles!] (enum)
        [JsonProperty("fsmoRoles")]
        public List<DomainControllerOperationMasterRoles>? FsmoRoles { get; set; }

        //      C# -> System.String? Password
        // GraphQL -> password: String (scalar)
        [JsonProperty("password")]
        public System.String? Password { get; set; }

        //      C# -> List<UnRecoveredDcInfoInput>? UnRecoveredDcInfo
        // GraphQL -> unRecoveredDcInfo: [UnRecoveredDcInfoInput!] (input)
        [JsonProperty("unRecoveredDcInfo")]
        public List<UnRecoveredDcInfoInput>? UnRecoveredDcInfo { get; set; }

        //      C# -> System.String? HostId
        // GraphQL -> hostId: String (scalar)
        [JsonProperty("hostId")]
        public System.String? HostId { get; set; }

        //      C# -> System.Boolean? ShouldResetKerberos
        // GraphQL -> shouldResetKerberos: Boolean (scalar)
        [JsonProperty("shouldResetKerberos")]
        public System.Boolean? ShouldResetKerberos { get; set; }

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

    } // class ActiveDirectoryForestRestoreConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types