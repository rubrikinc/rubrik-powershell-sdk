### RestoreActiveDirectoryForestInput
Request for creating active directory forest restore job.

- forestName: System.String
  - Name of the Active Directory Forest to restore.
- recoverJobConfigs: list of ActiveDirectoryForestRecoveryJobConfigInputs
  - List of Active Directory Forest Recovery job configurations.
- promoteJobConfigs: list of PromoteHostJobConfigInputs
  - List of Active Directory Promote Host job configurations.
