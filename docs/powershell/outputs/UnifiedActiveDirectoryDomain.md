### UnifiedActiveDirectoryDomain
Consolidated Active Directory Domain information from all the Rubrik clusters.

- id: System.String
  - Security Identifier (SID) of the Active Directory domain.
- name: System.String
  - Name of the Active Directory domain.
- domains: list of ActiveDirectoryDomains
  - All Active Directory Domains with same Security Identifier (SID).
- prerequisiteStatus: IrPrerequisiteCheckStatus
  - Configuration and prerequisite status of this Active Directory domain, rolled up across every check evaluated on its domain controllers. UNKNOWN when nothing is known about the domain.
- prerequisiteLastEvaluatedAt: DateTime
  - Time of the domain's latest round of prerequisite readings, the same time irPrerequisiteStatus reports. Null if the domain has never been evaluated.
- recoveryPlansInfo: list of RecoveryPlansInfos
  - List of recovery plans associated with the Active Directory Domain.
