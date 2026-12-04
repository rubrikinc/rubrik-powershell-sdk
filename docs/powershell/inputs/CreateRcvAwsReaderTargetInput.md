### CreateRcvAwsReaderTargetInput
Input for creating a reader location for a Rubrik Cloud Vault AWS archival location.

- clusterUuid: System.String
  - Field for specifying cluster UUID of the target.
- readerLocationName: System.String
  - Field for specifying the name of the Rubrik Cloud Vault AWS reader location.
- rcvAwsArchivalLocationName: System.String
  - Field for specifying the name of the owner location to connect to as a Reader.
- readerRetrievalMethod: ReaderRetrievalMethod
  - Field for specifying the metadata to retrieve from a target.
- archivalDataSourceIds: list of System.Strings
  - List of workload IDs on the original Rubrik cluster. This list should be empty for a full refresh.
- proxySettings: ProxySettingsInput
  - Proxy configuration for the reader Rubrik cluster to reach this Rubrik Cloud Vault AWS location.
- shouldBypassProxyForDatapaths: System.Boolean
  - When set, S3 object (data path) traffic bypasses the configured proxy while STS assume-role and KMS traffic continues to use it.
- privateConnectivity: RcvAwsPrivateConnectivityEndpointsInput
  - Customer-provided VPC interface endpoints for private connectivity.
- allowList: IpMappingInput
  - Customer IP allow list applied to the AWS perimeter.
