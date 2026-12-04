### ClusterNode
Rubrik cluster node.

- id: System.String
  - Node ID.
- brikId: System.String
  - Brik ID of the Rubrik cluster node.
- status: ClusterNodeStatus
  - Status of the Rubrik cluster node.
- ipAddress: System.String
  - IP address of the Rubrik cluster node.
- needsInspection: System.Boolean
  - Whether the node needs inspection.
- cpuCores: System.Int32
  - CPU cores count of the Rubrik cluster node.
- ram: System.Int64
  - RAM of the Rubrik cluster node, in bytes.
- clusterId: System.String
  - Rubrik cluster ID.
- networkSpeed: System.String
  - Network speed of the Rubrik cluster node.
- hostname: System.String
  - Hostname of the Rubrik cluster node.
- position: ClusterNodePosition
  - Rear view position of the Rubrik cluster node.
- platformType: ClusterNodePlatformType
  - Platform type of the Rubrik cluster node.
- interfaceCidrs: list of ClusterNodeInterfaceCidrs
  - Network interface of a Rubrik cluster node.
- hardwareHealth: list of HealthPolicyStatuss
  - Hardware health status of a Rubrik cluster node. The value is null when hardware health status is not available.
- role: ClusterNodeRole
  - Role of the node in a dynamic scaling cluster (NONE, STATIC, or DYNAMIC).
- subStatus: ClusterNodeSubStatus
  - Sub-status of the Rubrik cluster node providing additional status details.
- lastStatusChangeTime: DateTime
  - Timestamp of the last status change for the node.
- assetId: System.String
  - Hardware serial number of the node. Absent for virtual and cloud nodes,
and for Rubrik clusters below CDM 9.7.0. On multi-node appliances every
node in a chassis can report the same value; use boardSerialNumber to
identify an individual node.
- hardwareModel: System.String
  - Hardware model of the node: the Rubrik orderable part number for a Rubrik
appliance, for example RH-6408S-01, or the vendor's product name for
third-party hardware, for example ProLiant Compute DL325 Gen12, and for
models with no part number on record. Absent when unknown.
- hardwareKind: ClusterNodeHardwareKind
  - Whether the node is a Rubrik appliance or third-party hardware.
- hardwareVendor: System.String
  - Manufacturer of the node hardware, for example Supermicro or Dell Inc.
- applianceNodeType: System.String
  - Rubrik appliance node type, for example r6408S. Absent for third-party,
virtual and cloud nodes.
- boardSerialNumber: System.String
  - Baseboard serial number; identifies the individual node.
