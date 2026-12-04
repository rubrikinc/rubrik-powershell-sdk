### GithubOrganization
GitHub Organization.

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
- nativeId: System.String
  - Native ID of the GitHub organization.
- isRelic: System.Boolean
  - True if the GitHub organization is a relic.
- devOpsOrgType: DevopsOrgType
  - Type of the DevOps organization.
- lastRefreshTime: DateTime
  - Last refresh time of the GitHub organization.
- exocompute: DevOpsCloudNativeExocompute
  - Exocompute associated with the GitHub organization.
- backupLocation: DevOpsBackupLocation
  - Backup location associated with the GitHub organization.
- repoCount: System.Int32
  - Number of repositories in the GitHub organization.
- connectionStatus: DevopsConnectionStatus
  - Connection status of the GitHub organization.
- repoHostType: DevopsHostType
  - Exocompute host type of the GitHub organization.
- rubrikHostedExocompute: DevOpsRubrikHostedExocompute
  - Rubrik hosted exocompute associated with the GitHub organization.
- orgUrl: System.String
  - Canonical organization URL, e.g. "https://github.com/my-org" or
"https://acme.ghe.com/my-org" for GHEC data residency. Empty
for legacy orgs that pre-date the GHEC data residency migration.
- zeusState: DevopsZeusState
  - Zeus provisioning lifecycle state of the GitHub organization.
- patOwnerLogin: System.String
  - Login of the GitHub user who owns the personal access token set for the
GitHub organization. Empty when no token is set or its owner is unknown.
- patExpiry: DateTime
  - Expiry of the personal access token set for the GitHub organization.
Null when no token is set or the token does not expire.
- packagesFixedObjectId: System.String
  - Managed object UUID of the GitHub organization's packages fixed object.
Null when the organization packages fixed object has not been created
yet.
- patStatus: GitHubPersonalAccessTokenStatus
  - Whether the personal access token set for the GitHub organization can
be used for GitHub Packages protection, and if not, why. Unspecified when
no token is set.
- authorizedOperations: list of Operations
  - The authorized operations on the object.
- objectStats: DevOpsObjectStats
  - DevOps object stats aggregated across this organization's repositories (storage, snapshot timestamps, pull request and issue counts).
- slaPauseStatus: System.Boolean
  - Pause status of the effective SLA Domain of the hierarchy object.
- effectiveSlaDomain: SlaDomain
  - Effective SLA Domain of the hierarchy object.
- effectiveRetentionSlaDomain: SlaDomain
  - Effective retention of the SLA Domain of the hierarchy object.
- configuredSlaDomain: SlaDomain
  - SLA Domain configured for the hierarchy object.
- rscNativeObjectPendingSla: CompactSlaDomain
  - SLA Domain assignment which is pending on the Rubrik Security Cloud native objects.
- rscPendingObjectPauseAssignment: PendingObjectPauseAssignmentStatus
  - Pending pause or unpause assignment for RSC-native objects.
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
