### K8sProtectionSetUpdateConfigInput
Supported in v9.1+
Input to update a Kubernetes protection set.

- customResourceDependencies: list of CustomResourceDependencyInputs
  - Supported in v9.6+
Custom Resource types to capture alongside workloads. Only valid when rsType is "application". Replaces the existing CR dependency list.
- labelSelector: CdmLabelSelectorInput
  - Supported in v9.6+
v9.6: Label selector for entry-point workload filtering. Only valid when rsType is "application".
v9.7: Namespace label selector. Namespaces whose labels match are included, in addition to namespaceIncludePatterns. Only valid when rsType is "application". An empty selector (no matchLabels, no matchExpressions) clears it. After the update, the protection set must still have include patterns, a label selector, or both.
- namespaceExcludePatterns: list of System.Strings
  - Supported in v9.6+
Namespace patterns to exclude. Supports "regex:" prefix. Only valid when rsType is "application".
- definition: System.String
  - Supported in v9.1+
Definition of the Kubernetes protection set.
- namespaceIncludePatterns: list of System.Strings
  - Supported in v9.6+
v9.6: Namespace names to include. Required when rsType is "application". Use ["*"] for wildcard or ["regex:^..."] for patterns.
v9.7: Namespace names or patterns to include. At least one of namespaceIncludePatterns or labelSelector is required when rsType is "application". Use ["*"] for wildcard or ["regex:^..."] for patterns. An empty list leaves the stored value unchanged.
- hookConfigs: list of System.Strings
  - Supported in v9.1+
