### ProxmoxSnapshotNetworkAdapter
A network interface of a Proxmox virtual machine as the cluster recorded it when the snapshot was taken.

- nicKey: System.String
  - Proxmox config key of the interface, for example "net0".
- index: System.Int32
  - Numeric index of the interface, taken from its config key.
- model: System.String
  - Emulated network device model, for example "virtio" or "e1000".
- macAddress: System.String
  - MAC address of the interface.
- bridge: System.String
  - Bridge or SDN VNet the interface was attached to.
- vlanTag: System.Int32
  - VLAN tag of the interface.
