### StartActiveDirectorySnapshotComparisonInput
Request for initiating an AD snapshot comparison.

- source: ActiveDirectoryComparisonSnapshotInput
  - Source snapshot specification. Required. ods_config is not valid on source.
- target: ActiveDirectoryComparisonSnapshotInput
  - Target snapshot specification. Required.
- whiteListAttribute: list of System.Strings
  - Attributes to restrict the comparison to. Empty means all attributes.
- blackListAttribute: list of System.Strings
  - Attributes to exclude from the comparison.
