### VcfInstance
A VCF instance: one SDDC Manager in a VCF fleet.

- id: System.String
  - ID of the hierarchy object.
- name: System.String
  - Name of the hierarchy object.
- objectType: HierarchyObjectTypeEnum
  - Type of this object.
- slaAssignment: SlaAssignmentTypeEnum
  - SLA Domain assignment type for this object.
- logicalPath: list of PathNodes
  - Sequential list of the logical ancestors of this object.
- physicalPath: list of PathNodes
  - Sequential list of the physical ancestors of this object.
- effectiveSlaSourceObject: PathNode
  - Path node of the effective SLA Domain source.
- securityMetadata: SecurityMetadata
  - Security posture metadata.
- isReplica: System.Boolean
  - True if this object is a replica, its current cluster differs from its
source (primary) cluster. False if the object resides on its source
cluster. Null when the source cluster is unknown.
- cdmId: System.String
  - ID of the instance on the Rubrik cluster.
- clusterUuid: System.String
  - Rubrik cluster UUID.
- primaryClusterUuid: System.String
  - Primary Rubrik cluster UUID.
- address: System.String
  - Hostname or IP address of the SDDC Manager.
- version: System.String
  - SDDC Manager version.
- sddcManagerUuid: System.String
  - UUID of the SDDC Manager.
- isVcenterFilterEnabled: System.Boolean
  - Whether Rubrik manages only the selected vCenters of this instance.
- lastRefreshTime: DateTime
  - Time of the last completed refresh.
- connectionStatus: VcfConnectionStatus
  - Rubrik's connection status for the instance: the status the Rubrik cluster
recorded for it, or, when it recorded none this enum can show, the status
derived from the last completed refresh.
- vcenterFilterSelection: list of System.Strings
  - The vSphere instance UUIDs of the vCenter Servers selected for management,
as stored. Used only while isVcenterFilterEnabled is true.
- credentialSource: VcfInstanceCredentialSource
  - Where the SDDC Manager of this VCF instance, and the vCenter Servers that
follow the instance, get their credential: the VCF fleet's credential or
the instance's own. The credential itself never reaches Rubrik Security
Cloud.
- snapshotDistribution: SnapshotDistribution
  - Distribution of the snapshots of the hierarchy object.
- numWorkloadDescendants: System.Int32
  - Number of descendant workloads of this object.
- allTags: list of AssignedRscTags
  - RSC tags to which this hierarchy object is assigned.
- objectPauseStatus: ObjectPauseStatus
  - Pause status of the hierarchy object.
- objectBackupWindow: ObjectBackupWindowStatus
  - Object-level backup window status of the hierarchy object.
- legallyHeldSnapshotCount: System.Int32
  - Number of snapshots on legal hold for this object.
- futureLegalHoldInfo: FutureLegalHoldInfo
  - Future legal hold rule configured for this object, if any.
- allOrgs: list of Orgs
  - Organizations to which this hierarchy object belongs.
- slaPauseStatus: System.Boolean
  - Pause status of the effective SLA Domain of the hierarchy object.
- effectiveSlaDomain: SlaDomain
  - Effective SLA Domain of the hierarchy object.
- effectiveRetentionSlaDomain: SlaDomain
  - Effective retention of the SLA Domain of the hierarchy object.
- configuredSlaDomain: SlaDomain
  - SLA Domain configured for the hierarchy object.
- cluster: Cluster
  - Rubrik cluster where this object originated.
- cdmPendingObjectPauseAssignment: PendingObjectPauseAssignmentStatus
  - Object pause pending assignment details for CDM objects.
- pendingSla: SlaDomain
  - SLA Domain assignment of the object during the process of being communicated over to Rubrik CDM.
- pendingObjectDeletionStatus: PendingSnapshotsOfObjectDeletion
  - Mapping from object ID to pending object deletion status.
- replicatedObjects: list of CdmHierarchyObjects
  - Objects either replicated by this object or related to this object by replication.
- crossAccountReplicatedObjectInfos: list of CrossAccountReplicatedObjectInfos
  - Cross-account objects either replicated by this object or related to this object by replication.
- latestUserNote: LatestUserNote
  - Latest user note information.
- replicatedObjectCount: System.Int32
  - The number of objects either replicated by this object or related to this object by replication.
- authorizedOperations: list of Operations
  - The authorized operations on the object.
- primaryClusterLocation: DataLocation
  - The source cluster of this object. Returned as a data location because there is no guarantee that Rubrik has knowledge about the source cluster.
