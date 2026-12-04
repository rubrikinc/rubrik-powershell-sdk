### ProxmoxNicNetworkMappingInput
Mapping of a source network interface of a Proxmox virtual machine snapshot to a target network.

- nicKey: System.String
  - Required. Supported in v9.6+
Source network interface key, for example net1.
- networkId: System.String
  - Required. Supported in v9.6+
Target network. Export takes a ProxmoxNetwork ID; live mount takes a ProxmoxNetwork managed ID.
