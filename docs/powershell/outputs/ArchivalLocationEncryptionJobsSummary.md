### ArchivalLocationEncryptionJobsSummary
Summary of all encryption jobs of an archival location.

- lastRootKekRekeyStatus: ArchivalLocationEncryptionJobInfo
  - Info on the archival location's latest root key re-key.
- lastMasterKeyRekeyStatus: ArchivalLocationEncryptionJobInfo
  - Info on the archival location's latest master key re-key.
- lastKeyRotationStatus: ArchivalLocationEncryptionJobInfo
  - Info on the archival location's latest key rotation.
- automaticRotationFrequency: System.Int32
  - Archival location's automatic key rotation frequency in days.
