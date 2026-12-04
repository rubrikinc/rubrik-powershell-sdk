### K8sProtectionSetSummary
Supported in v9.1+
Key properties of a Kubernetes protection set.

- id: System.String
  - Required. Supported in v9.1+
ID of the Kubernetes protection set.
- name: System.String
  - Required. Supported in v9.1+
Name of the Kubernetes protection set.
- customResourceDependencies: list of CustomResourceDependencys
  - Supported in v9.6+
Custom Resource dependency list. Present for rsType "application" only.
- isArchived: System.Boolean
  - Whether the Kubernetes protection set has been deleted and is kept by the Rubrik cluster only for its existing snapshots.
- labelSelector: CdmLabelSelector
  - Supported in v9.6+
v9.6: Label selector for entry-point workload filtering. Present for rsType "application" only.
v9.7: Namespace label selector. Present for rsType "application" only.
- rsType: System.String
  - Required. Supported in v9.1+
v9.1-v9.5: Type of the Kubernetes protection set.
v9.6+: Type of the Kubernetes protection set. One of: namespace, cluster, application.
- slaProtection: SlaProtection
  - How the Kubernetes protection set is protected, computed by the Rubrik cluster from the stored effective SLA Domain of the protection set, including an SLA Domain inherited from the cluster. Use this, not effectiveSlaDomainId or configuredSlaDomainId, to display the protection of the protection set.
- namespaceExcludePatterns: list of System.Strings
  - Supported in v9.6+
Namespace exclusion patterns. Present for rsType "application" only.
- definition: System.String
  - Required. Supported in v9.1+
Definition of the Kubernetes protection set.
- namespaceIncludePatterns: list of System.Strings
  - Supported in v9.6+
Namespace names or patterns included in an Application Protection Set. Present for rsType "application" only.
- kubernetesNamespace: System.String
  - Supported in v9.1+
v9.1-v9.5: Kubernetes namespace to which the protection set belongs.
v9.6+: Kubernetes namespace to which the protection set belongs. Present for rsType "namespace" only.
- kubernetesClusterUuid: System.String
  - Required. Supported in v9.1+
ID of the Kubernetes cluster to which the protection set belongs.
- hookConfigs: list of System.Strings
  - Supported in v9.1+
