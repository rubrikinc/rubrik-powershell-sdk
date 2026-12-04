### RunCertificateRotationPrechecksReply
Result of the certificate rotation pre-checks.

- managedExternallyCount: System.Int32
  - The number of selected certificates currently managed externally.
- secondaryClustersOldCdmCount: System.Int32
  - The number of secondary clusters associated with the selected certificates that are running on an older Rubrik CDM version.
- renewableCertCount: System.Int32
  - The number of selected certificates that can be renewed. This includes certificates that are currently managed externally and certificates with secondary clusters that are running on an older Rubrik CDM version.
- nonRenewableCertCount: System.Int32
  - The number of selected certificates that cannot be renewed because the host or cluster is disconnected.
