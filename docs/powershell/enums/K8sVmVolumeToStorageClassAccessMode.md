### K8sVmVolumeToStorageClassAccessMode
Access mode for one destination volume of a Kubernetes virtual machine Live Mount storage migration.

- K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_ONCE - The volume can be mounted read-write by a single node.
- K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_ONLY_MANY - The volume can be mounted read-only by many nodes.
- K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_READ_WRITE_MANY - The volume can be mounted read-write by many nodes.
- K8S_VM_VOLUME_TO_STORAGE_CLASS_ACCESS_MODE_AUTO - The target storage class's storage profile decides the access mode.
