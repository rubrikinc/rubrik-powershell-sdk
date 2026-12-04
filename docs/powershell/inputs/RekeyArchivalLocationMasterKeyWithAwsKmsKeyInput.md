### RekeyArchivalLocationMasterKeyWithAwsKmsKeyInput
Input for rekeying the master key of the archival location with an AWS KMS key.

- locationId: System.String
  - Field for specifying location identifier of the archival location.
- existingRsaKey: System.String
  - Existing RSA key if archival location is encrypted by an RSA key.
- newAwsKmsKeyIdentifier: AwsKmsKeyIdentifierInput
  - Identifier for AWS KMS key to be used for rekeying the master key.
