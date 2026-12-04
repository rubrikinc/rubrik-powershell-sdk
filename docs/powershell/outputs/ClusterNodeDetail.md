### ClusterNodeDetail
Details of a Rubrik cluster node selected for removal.

- nodeId: System.String
  - ID of the node.
- chassisId: System.String
  - ID of the chassis that contains the node.
- platform: System.String
  - Platform of the node.
- status: System.String
  - Status of the node.
- useQuickDrain: System.Boolean
  - Specifies whether to use quick drain when removing the node.
- resetAfterRemoveType: ResetAfterRemoveType
  - Rubrik cluster reset type.
