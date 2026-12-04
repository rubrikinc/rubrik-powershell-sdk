### VsphereVirtualDisk
Virtual disk of a vSphere virtual machine.

- fid: System.String
- cdmId: System.String
- cdmVersion: System.String
- clusterUuid: System.String
- deviceKey: System.Int32
- excludeFromSnapshots: System.Boolean
- fileName: System.String
- size: System.Int64
- virtualMachineId: System.String
- virtualDeviceNode: System.String
  - The vCenter Virtual Device Node of the disk, such as SCSI(0:1). Null when
the cluster has not reported it.
- datastoreFid: System.String
  - The datastore that holds the virtual disk.
- datastore: VsphereDatastore
  - The datastore that holds the virtual disk.
