### CreateCloudNativeRcvAwsStorageSettingInput
Input for creating Rubrik Cloud Vault AWS storage settings.

- name: System.String
  - Name of the storage setting.
- region: RcsRegionEnumType
  - Rubrik Cloud Vault AWS location region. For source region template type, this field will be 'UNKNOWN_AWS_REGION'. For specific region template type, this field must be an AWS region supported for Rubrik Cloud Vault AWS in the selected storage tier.
- tier: RcsTierEnumType
  - Tier for the Rubrik Cloud Vault AWS location: Backup or Archive. Defaults to Backup.
- redundancy: RcvRedundancy
  - Redundancy for the Rubrik Cloud Vault AWS location. Defaults to multi-zone.
- cloudNativeLocTemplateType: CloudNativeLocTemplateType
  - Template type of the storage settings - SOURCE_REGION or SPECIFIC_REGION.
- enableSseWithCpk: System.Boolean
  - Specifies whether to use server side encryption for the Rubrik Cloud Vault AWS bucket.
- encryptionKeyInDer: System.String
  - Encryption key for the Rubrik Cloud Vault AWS location.
- awsKmsKey: AwsKmsKeyIdentifierInput
  - AWS KMS key for client-side encryption of the archival target.
