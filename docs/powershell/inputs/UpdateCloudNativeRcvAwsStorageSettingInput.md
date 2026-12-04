### UpdateCloudNativeRcvAwsStorageSettingInput
Input for updating an existing Rubrik Cloud Vault AWS storage setting.

- id: System.String
  - ID for the storage setting.
- name: System.String
  - Name of the storage setting.
- rcvTierOpt: RcsTierEnumType
  - New tier for the Rubrik Cloud Vault AWS location of this storage setting, also applied to its child locations. If omitted, the tier is unchanged.
