# New-RscMutationAwsNative
## Subcommands
### excludeebsvolumesfromsnapshot
Excludes EBS volumes attached to an EC2 instance from that instance's
snapshots, or includes them again. All changes apply together or not at
all.

- There is a single argument of type ExcludeAwsNativeEbsVolumesFromSnapshotInput.
- Returns System.String.
### startaccountdisablejob
Starts a job that turns off one protection feature on an AWS account,
optionally deleting the snapshots it took.

- There is a single argument of type StartAwsNativeAccountDisableJobInput.
- Returns AsyncJobStatus.
### startcreateebsvolumesnapshotsjob
Starts on-demand snapshots of EBS volumes. Each volume succeeds or fails
on its own, so the reply has a job ID or an error per volume.

- There is a single argument of type StartCreateAwsNativeEbsVolumeSnapshotsJobInput.
- Returns BatchAsyncJobStatus.
### startec2instancesnapshotsjob
Starts on-demand snapshots of EC2 instances. Each instance succeeds or
fails on its own, so the reply has a job ID or an error per instance.

- There is a single argument of type StartAwsNativeEc2InstanceSnapshotsJobInput.
- Returns BatchAsyncJobStatus.
### startexportebsvolumesnapshotjob
Starts a job that exports an EBS volume snapshot to a new EBS volume,
optionally replacing the volume attached to the source EC2 instance.

- There is a single argument of type StartExportAwsNativeEbsVolumeSnapshotJobInput.
- Returns AsyncJobStatus.
### startrdsinstancesnapshotsjob
Starts on-demand snapshots of RDS or Aurora instances. Each instance
succeeds or fails on its own, so the reply has a job ID or an error per
instance.

- There is a single argument of type StartAwsNativeRdsInstanceSnapshotsJobInput.
- Returns BatchAsyncJobStatus.
### startrefreshaccountsjob
Starts on-demand refreshes of AWS accounts. Each account succeeds or
fails on its own, so the reply has a job ID or an error per account.

- There is a single argument of type StartRefreshAwsNativeAccountsJobInput.
- Returns BatchAsyncJobStatus.
### startrestoreec2instancesnapshotjob
Starts an in-place restore of an EC2 instance from one of its snapshots.
An unset retrieval tier means the bulk tier.

- There is a single argument of type StartRestoreAwsNativeEc2InstanceSnapshotJobInput.
- Returns AsyncJobStatus.
