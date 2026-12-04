### SangforVmSubObject
A virtual disk captured in a Sangfor virtual machine snapshot. A field
is empty when Sangfor did not report it for the disk.

- diskId: System.String
  - ID of the snapshot disk, which is the disk's slot.
- fileSizeInBytes: System.Int64
  - Size of the disk in bytes.
- slot: System.String
  - The disk's slot in the virtual machine configuration, for example
"ide0".
- diskUid: System.String
  - Sangfor's disk ID, which names a slot of the virtual machine rather
than a physical disk.
- serialNumber: System.String
  - Serial number of the disk.
- adapterType: System.String
  - Disk controller type, for example "IDE".
- formatType: System.String
  - Storage allocation mode of the disk.
- diskType: System.String
  - Type of the disk, for example "VIRTUAL_DISK".
- datastoreId: System.String
  - Sangfor ID of the datastore that held the disk at backup time.
