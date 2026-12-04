### UpdateCloudNativeGcpStorageSettingInput
Input to update a storage setting for GCP.

- id: System.String
  - ID of the storage setting to update.
- name: System.String
  - Name of the GCP archival group.
- storageClass: GcpStorageClass
  - Storage class of the GCP archival group.
- bucketLabels: TagsInput
  - GCP target bucket labels. Replaces all existing labels.
- cmkInfo: list of GcpCmkInputs
  - List of customer managed key ring and key information for a region. Replaces the existing keys.
- bucketNetworkAccess: GcpBucketNetworkAccess
  - Network access setting for the GCP bucket. Replaces the existing setting.
