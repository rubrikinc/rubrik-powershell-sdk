### CreateCloudNativeRcvGcpStorageSettingInput
Input for creating Rubrik Cloud Vault GCP storage settings.

- name: System.String
  - Name of the storage setting.
- region: RcsRegionEnumType
  - Rubrik Cloud Vault GCP location region. For source region template type, this field will be 'UNKNOWN_GCP_REGION'. For specific region template type, this field must be a GCP region supported for Rubrik Cloud Vault GCP in the selected storage tier.
- tier: RcsTierEnumType
  - Tier for the Rubrik Cloud Vault GCP location supports Backup and Archive tier.
- cloudNativeLocTemplateType: CloudNativeLocTemplateType
  - Template type of the storage settings - SOURCE_REGION or SPECIFIC_REGION.
- gcpKmsKey: GcpKmsKeyIdentifierInput
  - GCP Cloud KMS key for client-side encryption of the archival target.
