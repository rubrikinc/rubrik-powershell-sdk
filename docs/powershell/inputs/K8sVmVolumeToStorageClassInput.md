### K8sVmVolumeToStorageClassInput
Destination settings for one virtual machine volume of a Kubernetes virtual machine Live Mount storage migration.

- volumeMode: K8sVmVolumeToStorageClassVolumeMode
  - Volume mode for this destination volume. When omitted, 'Filesystem'. 'Auto' takes the mode from the target storage class's storage profile.
- storageClassName: System.String
  - Required. Target storage class for this volume.
- destinationPvcName: System.String
  - Name for the destination PersistentVolumeClaim. When omitted, the migration controller names it after the source claim with a '-mig-xxxx' suffix. Supply it only when the name has to be pinned; nothing in the migration depends on knowing it in advance.
- accessMode: K8sVmVolumeToStorageClassAccessMode
  - Access mode for this destination volume. When omitted or 'Auto', the target storage class's storage profile decides.
- sourceVolumeName: System.String
  - Required. Name of the virtual machine volume to migrate, as listed in the virtual machine's volumes, not the PersistentVolumeClaim name.
