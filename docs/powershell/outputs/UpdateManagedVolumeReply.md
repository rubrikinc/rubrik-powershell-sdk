### UpdateManagedVolumeReply
Supported in v5.0+

- applicationTag: ManagedVolumeApplicationTag
  - Application whose data this Managed Volume will store. For example, Oracle, SAP HANA, MSSQL, etc.
- hostPatterns: list of System.Strings
  - Required. Supported in v5.0+
v5.0-v5.3: List of host patterns. A host pattern describes a set of hosts who can mount the host. It can either be a host name, a network in CIDR notation or hostnames matching wildcards * or ?
v6.0: List of host patterns. A host pattern describes a set of hosts who can mount the host. It can either be a host name, a network in CIDR notation or hostnames matching wildcards * or ?.
v7.0: List of host patterns. A host pattern describes a set of hosts that can mount the host. It can either be a host name, a network in CIDR notation or hostnames matching wildcards *, or ?.
v8.0+: List of host patterns. A host pattern describes a set of hosts that can mount the host. It can either be a host name, a network in CIDR notation or hostnames matching wildcards * or ?.
- isDeleted: System.Boolean
  - Required. Supported in v5.0+
v5.0-v5.3: Indicates whether the managed volume is deleted
v6.0: Indicates whether the managed volume is deleted.
v7.0+: Indicates if the Managed Volume is deleted.
- isRelic: System.Boolean
  - Required. Supported in v5.0+
v5.0-v6.0: Is managed volume a relic.
v7.0+: Indicates if the Managed Volume is a relic.
- isWritable: System.Boolean
  - Required. Supported in v5.0+
v5.0-v5.3: Indicates whether managed volume is open for writes
v6.0: Indicates whether managed volume is open for writes.
v7.0+: Indicates if the Managed Volume is open for writes.
- links: list of Links
  - Supported in v5.0+
v5.0-v6.0: List of links for the managed volume.
v7.0+: List of links for the Managed Volume.
- mainExport: ManagedVolumeExport
  - Supported in v5.0+
v5.0-v8.0:
v8.1+: The Main export of the Managed Volume.
- numChannels: System.Int32
  - Required. Supported in v5.0+
v5.0-v6.0: Number of channels to divide the volume into. Each channel provides a unique share to write to.
v7.0+: Number of channels to divide the Managed Volume into. Each channel provides a unique share for writing.
- pendingSnapshotCount: System.Int32
  - Required. Supported in v5.0+
v5.0-v6.0: Combined total of in-progress snapshots and pending snapshots.
v7.0+: Combined total of in-progress and pending snapshots.
- shareType: ManagedVolumeShareType
  - Required. Specifies if the Managed Volume is exported over NFS or SMB.
- smbDomainName: System.String
  - Supported in v5.0+
v5.0-v5.3: Valid Active Directory domain name for users accessing this managed volume over SMB
v6.0: Valid Active Directory domain name for users accessing this managed volume over SMB.
v7.0+: Valid Active Directory domain name for users accessing this Managed Volume over SMB.
- smbValidIps: list of System.Strings
  - Supported in v5.0+
v5.0-v5.3: List of valid SMB host IP addresses that can access the SMB share for this managed volume. This parameter is required when the value of shareType is SMB
v6.0: List of valid SMB host IP addresses that can access the SMB share for this managed volume. This parameter is required when the value of shareType is SMB.
v7.0+: List of valid SMB host IP addresses that can access the SMB share for this Managed Volume. This parameter is required when the value of shareType is SMB.
- smbValidUsers: list of System.Strings
  - Supported in v5.0+
v5.0-v5.3: List of valid usersnames in the domain that can access the SMB share for this managed volume. This parameter is required when the value of shareType is SMB
v6.0: List of valid usersnames in the domain that can access the SMB share for this managed volume. This parameter is required when the value of shareType is SMB.
v7.0+: List of valid usersnames in the domain that can access the SMB share for this Managed Volume. This parameter is required when the value of shareType is SMB.
- snapshotCount: System.Int32
  - Required. Supported in v5.0+
Number of snapshots.
- state: ManagedVolumeState
  - Required. Supported in v5.0+
v5.0-v5.3: Managed volume state like exported, resetting etc.,
v6.0: Managed volume state like exported, resetting etc.,.
v7.0: State of the Managed Volume. For example, exported, resetting etc.
v8.0+: State of the Managed Volume. For example, exported, resetting etc.,.
- subnet: System.String
  - Supported in v5.0+
v5.0-v6.0: Specify the subnet associated with the managed volume.
v7.0+: Specifies the subnet associated with the Managed Volume.
- usedSize: System.Int64
  - Required. Supported in v5.0+
v5.0-v6.0: Used capacity for the volume across all the channels in bytes.
v7.0+: Used capacity, in bytes, for the Managed Volume across all channels.
- volumeSize: System.Int64
  - Required. Supported in v5.0+
v5.0-v6.0: Maximum capacity for the volume across all the channels in bytes.
v7.0+: Maximum capacity, in bytes, for the Managed Volume across all channels.
- mvType: CdmManagedVolumeType
  - Type of the Managed Volume (SlaBased / AlwaysMounted).
- pendingSlaDomain: ManagedObjectPendingSlaInfo
  - Supported in v5.3+
Describes any pending SLA Domain assignment on this object.
- slaManagedVolumeDetails: SlaManagedVolumeDetail
  - Supported in v5.3+
The additional details specific to SLA Managed Volumes.
- snappable: CdmWorkload
  - The base workload object.
- protectionDate: DateTime
  - Supported in v9.7
UTC timestamp for when the Managed Volume became protected by its current SLA Domain. Omitted if no SLA Domain has been assigned. The value resets every time the SLA Domain changes, including a reassignment to Unprotected.
- slaProtection: SlaProtection
  - Supported in v9.7
How the Managed Volume is protected, computed by the Rubrik cluster from the stored effective SLA Domain of the Managed Volume. A Managed Volume has no parent to inherit an SLA Domain from. Use this, not effectiveSlaDomainId or configuredSlaDomainId, to display the protection of the Managed Volume.
