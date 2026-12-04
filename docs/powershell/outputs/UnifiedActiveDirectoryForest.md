### UnifiedActiveDirectoryForest
Consolidated Active Directory Forest information from all the Rubrik clusters.

- id: System.String
  - Sid of the root Active Directory domain.
- name: System.String
  - Name of the Active Directory Forest.
- forests: list of ActiveDirectoryForests
  - All Active Directory Forests with same name.
- unifiedDomains: list of UnifiedActiveDirectoryDomains
  - All Unified Active Directory Domains in the Forest.
- undiscoveredDomains: list of System.Strings
  - List of undiscovered domains.
- recentRestoreTaskchainId: System.String
  - Taskchain ID of the last restore job run on this Active Directory Forest.
- recoveryPlansInfo: list of RecoveryPlansInfos
  - List of recovery plans associated with the Active Directory Forest.
