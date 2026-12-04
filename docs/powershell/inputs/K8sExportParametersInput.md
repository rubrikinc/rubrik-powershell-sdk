### K8sExportParametersInput
Supported in v9.0+
v9.0: Input to export Kubernetes resources from a resource set snapshot.
v9.1+: Input to export Kubernetes resources from a protection set snapshot.

- targetNamespaceName: System.String
  - Required. Supported in v9.0+
v9.0-v9.3: The name of the new Kubernetes namespace that will be created. The resources will be exported to the new namespace.
v9.4+: The name of the new Kubernetes namespace that will be created. The resources will be exported to the new namespace. Set to empty string for cluster level export.
- filter: System.String
  - Supported in v9.0+
The filter for selecting resources from the snapshot to export.
- restoreOrderTimeoutPolicy: System.String
  - Supported in v9.6+
Specifies what happens when a namespace tier does not become ready within its readiness deadline during an ordered recovery. Specify 'Continue' to record a warning and recover the remaining tiers, or 'Abort' to stop the recovery and preserve the namespaces that were already recovered. By default, this value is 'Continue'. This field is ignored unless ordered recovery is enabled on the cluster.
- storageMapping: StorageMappingInput
  - Supported in v9.5+
The storage mapping to be used for the export operation.
- pvcNames: list of System.Strings
  - Supported in v9.1+
- transforms: K8sTransformsInput
  - Supported in v9.6+
Resource transformations to apply during the export operation.
- virtualMachineRunStrategy: System.String
  - Supported in v9.3+
Specifies the run strategy of the exported virtual machine.
- targetClusterId: System.String
  - Required. Supported in v9.0+
The UUID of the target Kubernetes cluster to which the resources should be exported.
- shouldDeleteNamespaceIfExportFailed: System.Boolean
  - Supported in v9.1+
v9.1-v9.5: Specifies whether to delete exported namespace if the export failed. By default, this value is false.
v9.6+: Specifies whether to delete exported namespace if the export failed. By default, this value is false. Requires the kupr service account to have delete permission on namespaces; the shipped ClusterRole does not grant it, in which case a Warning event is recorded and the namespace is kept. Only namespaces created by this job are deleted.
- ignoreErrors: System.Boolean
  - Supported in v9.0+
Specifies whether to ignore errors during the export operation. By default, this value is false.
- shouldKeepVirtualMachineMacAddresses: System.Boolean
  - Supported in v9.3+
Determines whether the MAC addresses of the network interfaces on the source virtual machine are assigned to the new virtual machine. Set to 'true' to keep the MAC addresses of the new virtual machine the same as the original virtual machine. Set to 'false' to assign new MAC addresses.
- namespaceMappings: NamespaceMappingInput
  - Optional mapping of source namespace names to target namespace names for Application Protection Set exports.
