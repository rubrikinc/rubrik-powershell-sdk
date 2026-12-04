# New-RscMutationCrossAccount
## Subcommands
### addcrossaccountserviceconsumer
Adds a consumer Rubrik Security Cloud (RSC) account to a cross-account pair; runs on the provider account's side.

- There is a single argument of type AddCrossAccountServiceConsumerInput.
- Returns AddCrossAccountServiceConsumerReply.
### createcrossaccountpair
Pairs a consumer and a provider Rubrik Security Cloud account using OAuth authorization.

- There is a single argument of type CreateCrossAccountPairInput.
- Returns System.String.
### createcrossaccountregoauthpayload
Creates the OAuth registration payload that starts cross-account pairing with a provider Rubrik Security Cloud account.

- There is a single argument of type CreateCrossAccountRegOauthPayloadInput.
- Returns CreateCrossAccountRegOauthPayloadReply.
### deletecrossaccountpair
Deletes a cross-account pair between two Rubrik Security Cloud accounts.

- There is a single argument of type DeleteCrossAccountPairInput.
- Returns System.String.
