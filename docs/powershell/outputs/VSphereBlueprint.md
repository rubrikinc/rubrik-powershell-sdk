### VSphereBlueprint
+
+

- cdmId: System.String
  - +
+
- children: list of VSphereVmChilds
  - +
+
- isRelic: System.Boolean
  - +
+
- status: AppBlueprintStatus
  - +
+
- rmStatus: AppBlueprintRmStatus
  - +
+
- currentFailoverStatus: AppBlueprintFailoverStatus
  - +
+
- lastFailoverStatus: AppBlueprintLastFailoverStatus
  - +
+
- lastFailoverTimeMillisOpt: System.Int64
  - +
+
- lastTestFailoverStatus: AppBlueprintLastFailoverStatus
  - +
+
- lastTestFailoverTimeMillisOpt: System.Int64
  - +
+
- isAssignedSlaSynced: System.Boolean
  - +
+
- isMount: System.Boolean
  - +
+
- mountTimeMillisOpt: System.Int64
  - +
+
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
- numChildren: System.Int32
  - Number of child objects of the Blueprint.
- childConnection: BlueprintChildConnection
  - The list of child objects in the Recovery Plan.
- recoveryInfo: BlueprintRecoveryRanges
  - The recovery ranges of the Recovery Plan.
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
- cdmLink: System.String
  - A link to view the workload on the Rubrik cluster. For dev use only.
- missedSnapshotConnection: MissedSnapshotCommonConnection
  - The list of missed snapshots for this workload.
- missedSnapshotGroupByConnection: MissedSnapshotGroupByConnection
  - The list of missed snapshots for this workload.
- snapshotConnection: CdmSnapshotConnection
  - The list of snapshots taken for this workload.
- snapshotGroupByConnection: CdmSnapshotGroupByConnection
  - Group-by connection for the snapshots of this workload.
- snapshotGroupBySummary: CdmSnapshotGroupBySummaryConnection
  - Group-by connection for the snapshots of this workload.
- newestIndexedSnapshot: CdmSnapshot
  - The most recent indexed snapshot of this workload.
- newestSnapshot: CdmSnapshot
  - The most recent snapshot of this workload.
- oldestSnapshot: CdmSnapshot
  - The oldest snapshot of this workload.
- onDemandSnapshotCount: System.Int32
  - The number of on-demand snapshots.
- newestArchivedSnapshot: CdmSnapshot
  - The newest snapshot archived to AWS.
- newestReplicatedSnapshot: CdmSnapshot
  - The newest snapshot replicated to a Rubrik cluster.
- lastFailover: Failover
  - last failover
- lastTestFailover: Failover
  - last test failover
