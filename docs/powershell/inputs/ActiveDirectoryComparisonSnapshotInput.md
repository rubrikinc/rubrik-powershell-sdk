### ActiveDirectoryComparisonSnapshotInput
Input specifying one snapshot for a comparison request.
Exactly one field must be set; proto oneof enforces mutual exclusion.
On the source side, ods_config is not valid -- the handler returns InvalidArgument.

- ref: RefOneof
  - The snapshot reference for one side of the comparison.
