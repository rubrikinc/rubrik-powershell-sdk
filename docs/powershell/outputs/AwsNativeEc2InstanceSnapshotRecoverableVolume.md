### AwsNativeEc2InstanceSnapshotRecoverableVolume
A volume captured in an AWS EC2 snapshot that can be recovered.

- volumeNativeId: System.String
  - Native ID (vol-...) of the source volume at backup time.
- volumeType: System.String
  - Type of the volume, for example gp3.
- devicePath: System.String
  - Device path the volume was attached at.
- sizeInGib: System.Int32
  - Size of the volume in GiB. Unset when unknown.
- isRootVolume: System.Boolean
  - Whether this is the root volume of the instance.
