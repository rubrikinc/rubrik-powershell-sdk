### StorageArrayDetail
Supported in v5.0+

- arrayType: StorageArrayType
  - Required. Supported in v5.0+
- caCerts: System.String
  - Supported in v5.0+
A digital certificate, or concatenated chain of digital certificates, that permits verification of the public key certificate of the storage array. Each certificate must be an X.509 certificate in Base64 encoded DER format and must start with -----BEGIN CERTIFICATE----- and end with -----END CERTIFICATE-----.
- connectionStatus: RefreshableObjectConnectionStatus
  - Supported in v5.0+
Connection status of a Storage Array.
- hostname: System.String
  - Required. Supported in v5.0+
Resolvable hostname or IPv4 address of the storage array.
- id: System.String
  - Required. Supported in v5.0+
- username: System.String
  - Required. Supported in v5.0+
- certificateRequiredDeadline: DateTime
  - Supported in v9.7
When operations on a storage array without a trusted certificate will start to fail unless an administrator re-onboards it or supplies its certificate. Absent unless Rubrik has flagged the storage array.
- isVolumeProtectionEnabled: System.Boolean
  - Supported in v9.6+
Whether Volume Protection features are enabled for this storage array. Optional for backward compatibility - older clusters omit this field.
- isIrisdbProtectionEnabled: System.Boolean
  - Supported in v9.7
Whether IrisDB Protection features are enabled for this storage array.
- isSnapshotOffloadingEnabled: System.Boolean
  - Supported in v9.6+
Whether Array Integration (Snapshot Offloading) features are enabled for this storage array. Optional for backward compatibility - older clusters omit this field.
