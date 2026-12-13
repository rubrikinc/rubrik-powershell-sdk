### AwsNativeEc2InstancePropertiesInput
EC2 instance properties captured with a snapshot and applied on export. In a
reply an unset field means the property was not captured; in an export input
an unset field means no override.

- imdsHttpTokens: Ec2HttpTokensState
  - HTTP tokens requirement of the instance metadata service.
- imdsHttpEndpoint: Ec2InstanceMetadataEndpointState
  - Whether the instance metadata endpoint is enabled.
- imdsHttpPutResponseHopLimit: System.Int32
  - Hop limit for instance metadata PUT responses, from 1 to 64.
- imdsInstanceMetadataTags: Ec2InstanceMetadataTagsState
  - Whether instance tags are readable from instance metadata.
- terminationProtection: System.Boolean
  - Whether termination protection is enabled.
- detailedMonitoring: System.Boolean
  - Whether detailed monitoring is enabled.
- volumes: list of AwsNativeEc2VolumePropertiesInputs
  - Per-volume properties, keyed by device path.
