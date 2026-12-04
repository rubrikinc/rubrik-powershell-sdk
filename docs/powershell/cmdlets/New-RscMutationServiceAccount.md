# New-RscMutationServiceAccount
## Subcommands
### create
Create a service account.

- There is a single argument of type CreateServiceAccountInput.
- Returns CreateServiceAccountReply.
### delete
Delete specified service accounts.

- There is a single argument of type DeleteServiceAccountsFromAccountInput.
- Returns System.Boolean.
### rotate
Issues a new client secret for a service account and ends sessions that used the old one. When quorum
authorization protects the account, the reply also lists the quorum authorization policies whose exemptions for
this account were suspended.

- There is a single argument of type RotateServiceAccountSecretInput.
- Returns RotateServiceAccountSecretReply.
### update
Updates a service account's description, the only property it can change, and returns the account.

- There is a single argument of type UpdateServiceAccountInput.
- Returns UpdateServiceAccountReply.
