### AwsNativeEc2VolumePropertiesInput
EC2 per-volume properties, keyed by device path.

- devicePath: System.String
  - Device path of the volume, for example /dev/xvda.
- sourceVolumeNativeId: System.String
  - Native ID of the source volume at this device path. Set in replies and
ignored on input, because the recovered volumes do not exist yet when the
export is requested.
- deleteOnTermination: System.Boolean
  - Whether the volume is deleted when the instance terminates.
