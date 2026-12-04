### K8sVirtualMachineDiskFilter
Filter for Kubernetes virtual machine disks.

- name: System.String
  - Name of the Kubernetes virtual machine disk.
- clusterUuid: list of System.Strings
  - UUID of the Rubrik cluster.
- sourceVmId: System.String
  - UUID of the source Kubernetes virtual machine.
- liveMountId: System.String
  - UUID of a Kubernetes virtual machine Live Mount. Restricts the disks to
the volumes Rubrik storage serves to that Live Mount, excluding, for a
virtual disk mount, the target virtual machine's own disks. A volume
already migrated off Rubrik storage is backed by a new
PersistentVolumeClaim and is excluded too.
