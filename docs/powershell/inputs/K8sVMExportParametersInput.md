### K8sVMExportParametersInput
Supported in v9.3+
Input to export Kubernetes resources from a virtual machine snapshot.

- targetNamespaceName: System.String
  - Required. Supported in v9.3+
The virtual machine will be exported to this namespace. If the namespace does not exist, it will be created.
- filter: System.String
  - Supported in v9.3+
The filter for selecting resources from the snapshot to export.
- runStrategy: System.String
  - Supported in v9.3+
v9.3-v9.5: Specifies the run strategy of the exported virtual machine.
v9.6+: Specifies the run strategy of the exported virtual machine. Allowed values are Always, Halted, Manual, RerunOnFailure, Once, or empty to keep the source value.
- storageMapping: StorageMappingInput
  - Supported in v9.5+
The storage mapping to be used for the export operation.
- pvcNames: list of System.Strings
  - Restore only the named disks. The virtual machine is applied with all of its volumes, so a disk not named here must already exist in the target namespace, otherwise the virtual machine stays unschedulable until it does.
- transforms: K8sTransformsInput
  - Supported in v9.6+
Resource transformations to apply during the export operation.
- targetClusterId: System.String
  - Required. Supported in v9.3+
The UUID of the target Kubernetes cluster to which the resources should be exported.
- ignoreErrors: System.Boolean
  - Supported in v9.3+
Specifies whether to ignore errors during the export operation.
- shouldKeepMacAddresses: System.Boolean
  - Supported in v9.3+
v9.3-v9.5: Determines whether the MAC addresses of the network interfaces on the source virtual machine are assigned to the new virtual machine. Set to 'true' to keep the MAC addresses of the new virtual machine the same as the original virtual machine. Set to 'false' to assign new MAC addresses.
v9.6+: Determines whether the MAC addresses of the network interfaces on the source virtual machine are assigned to the new virtual machine. Set to 'true' to keep the MAC addresses of the new virtual machine the same as the original virtual machine. Set to 'false' to assign new MAC addresses. Defaults to false when exporting to a different namespace on the source cluster, true otherwise.
