### ProvisionCloudDirectCloudVmInput
Input for provisioning a NAS Cloud Direct virtual machine.

- clusterUuid: System.String
  - The UUID of the NAS Cloud Direct cluster to provision the virtual machine for.
- cloudProvider: CloudDirectCloudProvider
  - Cloud provider to provision the virtual machine in.
- cloudRegion: System.String
  - Cloud region to provision the virtual machine in.
- listRegions: System.Boolean
  - Indicates whether to include image IDs for all available regions.
Mutually exclusive with the cloud_region argument.
- architecture: CloudDirectVmArchitecture
  - CPU architecture of the virtual machine image. When unspecified, the
AMD64 image is provisioned. ARM64 is accepted only for AWS, and only
when cloudDirectArm64Enabled reports awsEnabled as true for the cluster.
