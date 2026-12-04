# New-RscMutationCloudAccount
## Subcommands
### addgithub
Adds a GitHub cloud account for the specified organization.

- There is a single argument of type AddGitHubCloudAccountInput.
- Returns System.String.
### assigntocluster
Assign the cloud account to the specified Rubrik cluster.

- There is a single argument of type AssignCloudAccountToClusterInput.
- Returns AssignCloudAccountToClusterReply.
### deletegithub
Deletes a GitHub cloud account for the specified organization.

- There is a single argument of type DeleteGitHubCloudAccountInput.
- Returns System.String.
### forcedelete
Starts a job that force-deletes a cloud account from Rubrik. Check first
with forceDeleteCloudAccountEligibility; returns the job ID.

- There is a single argument of type ForceDeleteCloudAccountInput.
- Returns AsyncJobStatus.
### mapexocomputeaccount
Maps cloud accounts to an Exocompute account, so their protection tasks
run on that account's Exocompute.

- There is a single argument of type MapCloudAccountExocomputeAccountInput.
- Returns MapCloudAccountExocomputeAccountReply.
### unmapexocomputeaccount
Unmap cloud accounts from the mapped Exocompute account.

- There is a single argument of type UnmapCloudAccountExocomputeAccountInput.
- Returns UnmapCloudAccountExocomputeAccountReply.
### updatecertificateusages
Updates certificate usage for a specified cloud account and type.

- There is a single argument of type UpdateCertificateUsagesForCloudAccountInput.
- Returns System.String.
### updategithub
Updates a GitHub cloud account for the specified organization.

- There is a single argument of type UpdateGitHubCloudAccountInput.
- Returns System.String.
