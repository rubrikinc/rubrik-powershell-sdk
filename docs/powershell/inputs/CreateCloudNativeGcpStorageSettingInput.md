### CreateCloudNativeGcpStorageSettingInput
Input to create a storage setting for GCP.

- name: System.String
  - Name of the GCP storage setting.
- cloudAccountId: System.String
  - Cloud account ID of the GCP storage setting.
- bucketPrefix: System.String
  - Bucket prefix of the GCP storage setting.
- storageClass: GcpStorageClass
  - Storage class of the GCP storage setting.
- region: GcpRegion
  - Region of the GCP storage setting. Not set for the source region template type.
- cmkInfo: list of GcpCmkInputs
  - List of customer managed key ring and key information for a region.
- cloudNativeLocTemplateType: CloudNativeLocTemplateType
  - Template type of the storage setting - SOURCE_REGION or SPECIFIC_REGION.
- bucketLabels: TagsInput
  - GCP target bucket labels.
- bucketNetworkAccess: GcpBucketNetworkAccess
  - Network access setting for the GCP bucket.
- gcpKmsKey: GcpKmsKeyIdentifierInput
  - GCP Cloud KMS key for client-side encryption of the archival target.
- customPlacement: GcpCustomPlacementInput
  - The two regions of a custom dual-region bucket. Only valid for the specific region template type.
The service resolves the pair to the GCS bucket location and, when region is set,
rejects a region that does not match the resolved location.
