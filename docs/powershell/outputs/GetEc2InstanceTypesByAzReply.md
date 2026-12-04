### GetEc2InstanceTypesByAzReply
GetEc2InstanceTypesByAzReply represents the response object for
GetEc2InstanceTypesFromAWSByAZ RPC call.

- instanceTypesByAz: list of InstanceTypesPerAzs
  - InstanceTypesPerAz represents EC2 instance types available
in a specific availability zone.
- permissionsAvailable: System.Boolean
  - Flag indicating if customer has relevant
permissions to list ec2 instance types from AWS.
