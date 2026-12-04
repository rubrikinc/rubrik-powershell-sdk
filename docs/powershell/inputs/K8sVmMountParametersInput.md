### K8sVmMountParametersInput
Supported in v9.4+
Input to mount a Kubernetes virtual machine snapshot to a target cluster and namespace.

- targetVmName: System.String
  - Supported in v9.5+
Name of the target virtual machine to which the volumes should be attached. If specified, the volumes will be attached to the existing virtual machine. If not specified, a new virtual machine will be created.
- shouldRemoveNetwork: System.Boolean
  - Supported in v9.4+
Specifies whether to remove network configuration on the new virtual machine. Default value is false.
- newVmName: System.String
  - Supported in v9.4+
Name of the new virtual machine created by the mount operation. If not specified, a default name will be generated.
- targetClusterId: System.String
  - Required. Supported in v9.4+
The UUID of the target Kubernetes cluster where the virtual machine should be mounted.
- shouldMigrateImmediately: System.Boolean
  - Specifies whether to migrate the storage of the Live Mount off Rubrik storage onto cluster-native storage as soon as the mount succeeds. The migration runs as a separate job and does not change the power state of the virtual machine. When the migration completes, the Live Mount is removed and the virtual machine stays on its new storage. If the migration cannot start, the Live Mount is kept. Default value is false.
- storageMigrationConfig: K8sVmStorageMigrationConfigInput
  - Destination of the storage migration that shouldMigrateImmediately starts. Used only when shouldMigrateImmediately is true. When omitted, every volume served by Rubrik storage moves to the cluster's default storage class, and the cluster chooses the volume and access modes.
- targetNamespaceId: System.String
  - Required. Supported in v9.4+
The UUID of the target Kubernetes namespace where the virtual machine should be mounted.
- pvcsToMount: list of System.Strings
  - Supported in v9.5+
The names of the PersistentVolumeClaims (PVCs) to mount.
- newRunStrategy: System.String
  - Supported in v9.4+
Specifies the run strategy of the mounted virtual machine.
- shouldKeepMacAddresses: System.Boolean
  - Supported in v9.4+
Determines whether the MAC addresses of the network interfaces on the source virtual machine are assigned to the new virtual machine. Set to 'true' to keep the MAC addresses of the new virtual machine the same as the original virtual machine. Set to 'false' to assign new MAC addresses. The default is 'false'.
- isVirtualDiskMount: System.Boolean
  - Supported in v9.5+
Specifies whether the mount operation is for virtual disk only. Default value is false.
