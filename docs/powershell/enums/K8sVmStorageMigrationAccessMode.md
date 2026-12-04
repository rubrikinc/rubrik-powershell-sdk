### K8sVmStorageMigrationAccessMode
Access mode for every destination volume of a Kubernetes virtual machine Live Mount storage migration.

- K8S_VM_STORAGE_MIGRATION_CONFIG_ACCESS_MODE_READ_WRITE_ONCE - The volume can be mounted read-write by a single node.
- K8S_VM_STORAGE_MIGRATION_CONFIG_ACCESS_MODE_READ_ONLY_MANY - The volume can be mounted read-only by many nodes.
- K8S_VM_STORAGE_MIGRATION_CONFIG_ACCESS_MODE_READ_WRITE_MANY - The volume can be mounted read-write by many nodes.
- K8S_VM_STORAGE_MIGRATION_CONFIG_ACCESS_MODE_AUTO - The target storage class's storage profile decides the access mode.
