### AwsNativeCidrMappingWithSubnets
CIDR mapping with subnet mappings (for existing VPC validation).

- sourceCidr: System.String
  - Source CIDR block from backup.
- targetCidr: System.String
  - Target CIDR block in existing VPC.
- subnetMappings: list of AwsNativeSubnetMappings
  - List of subnet mappings for this CIDR pair, sorted by subnet_name.
