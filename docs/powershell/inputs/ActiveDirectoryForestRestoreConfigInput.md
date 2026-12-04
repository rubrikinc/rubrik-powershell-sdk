### ActiveDirectoryForestRestoreConfigInput
Supported in v9.2+

- recoveryMethod: RecoveryMethod
  - Supported in v9.5+
Recovery method for the domain controller. When set, takes precedence over isBmr.
- clientDnsRecoveryType: DnsRecoveryType
  - Supported in v9.4+
DNS recovery type for the restored domain controller.
- shouldRebuildGc: System.Boolean
  - Supported in v9.2+
Whether to rebuild global catalog or not.
- dsrmAdminPassword: System.String
  - Supported in v9.5+
Directory Services Restore Mode admin password. Required for application-only forest recovery.
- dnsDelegationConfigs: list of DnsDelegationConfigInputs
  - Supported in v9.2+
Configuration for the delegation records to add.
- clientDnsStaticIps: list of System.Strings
  - Supported in v9.3+
If recovering to an alternate host, this should be the list of DNS server IP addresses if the original domain controller was assigned with static IP address.
- snapshotId: System.String
  - Required. Supported in v9.2+
Snapshot ID of the Active Directory Domain Controller to be used for recovery.
- isBmr: System.Boolean
  - Supported in v9.4+
v9.4: Whether to perform BMR recovery or system state.
v9.5+: Deprecated -- use recoveryMethod instead. Whether to perform BMR recovery or system state.
- shouldCleanupUnrecoveredDcMetadata: System.Boolean
  - Supported in v9.5+
Whether to cleanup metadata of unrecovered DCs or not.
- trustSecret: System.String
  - Supported in v9.2+
Secret to be used to reset inter domain trusts.
- winTimeServers: list of System.Strings
  - Supported in v9.2+
List of hostnames or IP addresses of the time servers.
- recoveredDcInfo: list of RecoveredDcInfoInputs
  - Supported in v9.4+
Information about domain controllers that are being recovered.
- clientDnsIps: list of System.Strings
  - Supported in v9.2+
List of IP addresses of the DNS servers.
- networkInterfaceSetting: NetworkInterfaceSetting
  - Supported in v9.4+
Network settings of the restored Domain Controller.
- dcsToCleanUp: list of System.Strings
  - Supported in v9.2+
v9.2-v9.3: Hostnames of all DCs to remove from domain.
v9.4+: (DEPRECATED) Use unRecoveredDcInfo instead. Hostnames of all DCs to remove from domain.
- fsmoRoles: list of DomainControllerOperationMasterRoless
  - Supported in v9.2+
Roles to assign to the restored DC.
- password: System.String
  - Supported in v9.2+
Password for the specified user. This should be the password of the user in the snapshot.
- unRecoveredDcInfo: list of UnRecoveredDcInfoInputs
  - Supported in v9.4+
Information about domain controllers that are not being recovered.
- hostId: System.String
  - Supported in v9.2+
ID of the host on which the restore must be performed. Leave empty to restore to the original host.
- shouldResetKerberos: System.Boolean
  - Supported in v9.2+
Whether to reset kerberos tickets or not.
- username: System.String
  - Supported in v9.2+
User with domain admin level privileges to perform post recovery orchestration steps. This user should exist in the snapshot.
