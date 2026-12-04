### DeleteKmipServerInput
Input required to delete a KMIP server from multiple Rubrik clusters.

- serverAddress: System.String
  - Address of the KMIP server.
- clusterIds: list of System.Strings
  - IDs of the Rubrik clusters.
- entities: list of KmipProtectedEntitys
  - The entities to remove from the KMIP server.
