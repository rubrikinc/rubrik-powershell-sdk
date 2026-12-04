### ValidateVpcForRecoveryReply
ValidateVpcForRecoveryReply is the response message
for the ValidateVpcForRecovery RPC call.

- validationStatus: AwsNativeVpcValidationStatus
  - Validation status.
- cidrMappings: list of AwsNativeCidrMappingWithSubnetss
  - List of CIDR mappings with their subnet mappings, if VPC is valid.
