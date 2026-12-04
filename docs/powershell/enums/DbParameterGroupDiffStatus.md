### DbParameterGroupDiffStatus
Outcome of comparing one DB parameter group with a snapshot.

- UNKNOWN - No comparison was requested, or the caller may not export the snapshot.
- COMPARED - The group was compared with the values captured in the snapshot.
- NOT_CAPTURED - The snapshot carries no captured values to compare with.
- SKIPPED_MISSING_PERMISSION - The target account lacks the describe parameters permissions.
- TIMED_OUT - The group was not compared before the cap or the deadline.
- DESCRIBE_FAILED - Describing the group failed for a reason other than AWS denying access.
- PERMISSION_DENIED - AWS denied describing this group, although the account-level describe
permissions are present.
- ENGINE_FAMILY_CHANGED - The request's parameter group family, or its engine, differs from the
snapshot's, as in an export to a new major version, so there is nothing
to compare.
- NOT_COMPUTED - The comparison was requested but could not be computed, for example
because a lookup it depends on failed.
