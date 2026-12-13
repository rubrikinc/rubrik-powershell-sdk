### ProxmoxVmExportSnapshotJobConfigInput
Configuration for Proxmox virtual machine export job.

- vmId: System.Int32
  - Supported in v9.5+
The Proxmox ID for the virtual machine.
- shouldDisconnectNetwork: System.Boolean
  - Supported in v9.6+
Create every network interface disconnected from its network. Default is false.
- powerOn: System.Boolean
  - Specifies whether the virtual machine should be powered on after export. The default value is false.
- storageId: System.String
  - Supported in v9.5+
The ID for the target storage domain for exporting the snapshot.
- diskToStorageMap: list of DiskToStorageInputs
  - Supported in v9.5+
Disk to storage mapping.
- snapshotId: System.String
  - Required. Supported in v9.5+
The ID of the snapshot to export.
- shouldRestoreFirewallConfig: System.Boolean
  - Restore the virtual machine's firewall options, rules, IPSets and aliases from the snapshot. Requires nicNetworkMappings. The recovery fails if the snapshot has no firewall configuration, the target datacenter firewall is turned off, a referenced datacenter security group, IPSet or alias is missing, or the configuration cannot be applied. Default is false.
- nodeId: System.String
  - Required. Supported in v9.5+
The ID of the target Proxmox node for exporting the snapshot.
- nicNetworkMappings: list of ProxmoxNicNetworkMappingInputs
  - Supported in v9.6+
One mapping per source network interface. When set, every interface is recovered and networkId must equal the mapping of the lowest-numbered interface, net0 when the virtual machine has it.
- networkId: System.String
  - Required. Supported in v9.5+
Network to use in the new virtual machine.
- shouldPreserveMacAddress: System.Boolean
  - Supported in v9.6+
Keep source MAC addresses. Requires nicNetworkMappings. Default is false.
- shouldRestoreDiskSettings: System.Boolean
  - Restore each disk's settings (discard, SSD emulation, IO thread, cache, I/O limits, serial number, WWN and similar) from the snapshot. Settings the target cannot accept are skipped with a warning event. Default is false.
- vmName: System.String
  - Supported in v9.5+
The name of the target Proxmox virtual machine.
