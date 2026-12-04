### TaggedObject
Tagged object.

- id: System.String
  - ID of the tagged object.
- name: System.String
  - Name of the tagged object.
- objectType: ManagedObjectType
  - Object type of the tagged object.
- clusterId: System.String
  - Rubrik cluster ID of the tagged object.
- clusterName: System.String
  - Rubrik cluster of the tagged object.
- systemTagObjectType: SystemTagObjectType
  - System tag Object type of the tagged object.
- isClusterDisconnected: System.Boolean
  - Specifies whether the workload cluster for the tagged object is disconnected from the Rubrik cluster.
- key: System.String
  - Key of the RSC tag the object is tagged with.
For single-value tags, this will be empty and only value is set.
- value: System.String
  - Value of the RSC tag the object is tagged with.
For single-value tags, only this field is set.
