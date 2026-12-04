### StorageArrayCertificateSource
Supported in v9.7
Where the certificate a storage array request pins comes from. Supplied means the request provides it in caCerts or certificateId. TrustOnFirstUse means Rubrik trusts the certificate the storage array presents when the request runs, which on an update re-onboards the storage array.

- STORAGE_ARRAY_CERTIFICATE_SOURCE_SUPPLIED
- STORAGE_ARRAY_CERTIFICATE_SOURCE_TRUST_ON_FIRST_USE
