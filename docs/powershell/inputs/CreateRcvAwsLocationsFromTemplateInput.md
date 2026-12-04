### CreateRcvAwsLocationsFromTemplateInput
Input for creating Rubrik Cloud Vault AWS locations.

- name: System.String
  - Name of the Rubrik Cloud Vault AWS location.
- tier: RcsTierEnumType
  - Tier for the Rubrik Cloud Vault AWS location.
- redundancy: RcvRedundancy
  - Redundancy for the Rubrik Cloud Vault AWS location.
- region: RcsRegionEnumType
  - Region for the Rubrik Cloud Vault AWS location.
- rsaKey: System.String
  - RSA key for the Rubrik Cloud Vault AWS location.
- clusterUuidList: list of System.Strings
  - List of Rubrik cluster UUIDs.
- shouldBypassProxy: System.Boolean
  - Specifies whether the proxy settings must be bypassed for the Rubrik Cloud Vault AWS archival target.
- awsKmsKey: AwsKmsKeyIdentifierInput
  - AWS KMS key to encrypt the archival target.
- enableSseWithCpk: System.Boolean
  - Specifies whether to use server side encryption for the Rubrik Cloud Vault AWS bucket.
- proxySettings: ProxySettingsInput
  - Proxy configuration for the Rubrik cluster to reach this Rubrik Cloud Vault AWS location.
- shouldBypassProxyForDatapaths: System.Boolean
  - When set, S3 object (data path) traffic bypasses the configured proxy while STS assume-role and KMS traffic continues to use it.
- privateConnectivity: RcvAwsPrivateConnectivityEndpointsInput
  - Customer-provided VPC interface endpoints for private connectivity.
- allowList: IpMappingInput
  - Customer IP allow list applied to the AWS perimeter.
