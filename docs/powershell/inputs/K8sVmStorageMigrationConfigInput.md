### K8sVmStorageMigrationConfigInput
Configuration for migrating a Kubernetes virtual machine Live Mount onto cluster-native storage. Provide exactly one of storageClassName, to move every volume served by Rubrik storage to one storage class, or volumeStorageClassMappings, to choose the destination of each such volume.

- volumeStorageClassMappings: list of K8sVmVolumeToStorageClassInputs
  - Destination of each volume served by Rubrik storage, one entry per volume. Required unless storageClassName is provided, and must not be combined with it, volumeMode or accessMode. Every volume served by Rubrik storage must have an entry.
- volumeMode: K8sVmStorageMigrationVolumeMode
  - Volume mode for every destination volume. Allowed only with storageClassName. When omitted, 'Filesystem'. 'Auto' takes the mode from the target storage class's storage profile.
- storageClassName: System.String
  - Target storage class for every volume served by Rubrik storage. Required unless volumeStorageClassMappings is provided, and must not be combined with it.
- accessMode: K8sVmStorageMigrationAccessMode
  - Access mode for every destination volume. Allowed only with storageClassName. When omitted or 'Auto', the target storage class's storage profile decides, which keeps the virtual machine live-migratable wherever the class supports a shared mode.
