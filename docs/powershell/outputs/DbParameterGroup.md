### DbParameterGroup
Represents a DB parameter group in AWS.

- name: System.String
  - Name of the DB parameter group.
- family: System.String
  - Family name of the DB parameter group.
- arn: System.String
  - Amazon Resource Name (ARN) of the DB parameter group.
- rdsType: AwsNativeRdsType
  - Type of RDS deployment.
- diffStatus: DbParameterGroupDiffStatus
  - Outcome of the comparison with the snapshot. Unspecified when no
comparison was requested or the caller may not export the snapshot.
- diffRows: list of DbParameterValueDiffs
  - Parameters whose value differs from the snapshot.
- sourceParameterGroupName: System.String
  - Name of the parameter group the snapshot's source database used, as
recorded in the snapshot metadata. Set whenever the caller may export
the snapshot and its metadata could be read, even when the diff itself
was not computed. The same on every entry of a reply.
- diffTruncated: System.Boolean
  - True when the number of groups compared was capped or the comparison hit
its deadline. The same on every entry of a reply.
