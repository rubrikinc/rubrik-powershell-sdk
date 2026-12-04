### AwsNativeVpcInfo
VPC information from snapshot.

- vpcName: System.String
  - VPC name.
- vpcId: System.String
  - VPC ID.
- cidrBlocks: list of System.Strings
  - List of CIDR blocks for this VPC.
- subnets: list of AwsNativeSubnetInfos
  - Subnet information.
- region: System.String
  - AWS region where VPC exists.
