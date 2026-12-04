### GetEc2InstanceTypesByAzReq
GetEc2InstanceTypesByAzReq represents the request object for
GetEC2InstanceTypesFromAWSByAZ RPC call.

- awsAccountRubrikId: System.String
  - Rubrik ID of the AWS account.
- region: AwsNativeRegion
  - Region associated with the availability zones for which we are listing EC2
instance types.
- availabilityZones: list of System.Strings
  - Availability zones for which we are listing EC2 instance types.
