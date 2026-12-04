### CreateRcvGcpReaderTargetInput
Input for creating a reader location for a Rubrik Cloud Vault GCP archival location.

- clusterUuid: System.String
  - Field for specifying cluster UUID of the target.
- readerLocationName: System.String
  - Field for specifying the name of the Rubrik Cloud Vault GCP reader location.
- rcvGcpArchivalLocationName: System.String
  - Field for specifying the name of the owner location to connect to as a Reader.
- readerRetrievalMethod: ReaderRetrievalMethod
  - Field for specifying the metadata to retrieve from a target.
- archivalDataSourceIds: list of System.Strings
  - List of workload IDs on the original Rubrik cluster. This list should be empty for a full refresh.
- proxySettings: ProxySettingsInput
  - Proxy configuration for the reader Rubrik cluster to reach this Rubrik Cloud Vault GCP location.
