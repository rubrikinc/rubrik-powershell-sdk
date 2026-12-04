# New-RscMutationRcv
## Subcommands
### approveprivateendpoint
Approves a pending private endpoint request for a Rubrik Cloud Vault
location. Once approved, the Rubrik cluster can send data to and from the
Rubrik-hosted storage account over the private link.

- There is a single argument of type ApproveRcvPrivateEndpointInput.
- Returns ApproveRcvPrivateEndpointReply.
### createlocationsfromtemplate
Creates Rubrik Cloud Vault Azure locations from a location template. For AWS, use createRcvAwsLocationsFromTemplate.

- There is a single argument of type CreateRcvLocationsFromTemplateInput.
- Returns list of Targets.
### createprivateendpointapprovalrequest
Registers a private endpoint that you created in your Azure subscription
for a Rubrik Cloud Vault Azure location, and returns the storage account
ID and request message to use for the private endpoint connection. After
Rubrik approves the connection, the Rubrik cluster can reach the location
through the private endpoint.

- There is a single argument of type CreateRcvPrivateEndpointApprovalRequestInput.
- Returns CreateRcvPrivateEndpointApprovalRequestReply.
### triggergrscustomfailover
Starts a customer-initiated failover of a geo-redundant Rubrik Cloud
Vault Azure location to its other region: a location on its primary
region fails over to the secondary, and a location on its secondary
region fails back to the primary. Fails unless a quorum authorization
policy covers this action (check with isTriggerRcvGrsTprConfigured), or
while a redundancy change is in progress.

- There is a single argument of type TriggerRcvGrsCustomFailoverInput.
- Returns System.String.
### updatedestinationroleformigration
Updates the destination role ARN (Amazon Resource Name) used when AWS
DataSync migrates an S3 or S3-compatible location to Rubrik Cloud Vault
from the customer's environment.

- There is a single argument of type UpdateDestinationRoleForRcvMigrationInput.
- Returns UpdateDestinationRoleForRcvMigrationReply.
### updateencryptionkeyformigration
Provides the RSA encryption key of a Rubrik cluster archival location that
is being migrated to Rubrik Cloud Vault. A migration must be in progress.

- There is a single argument of type UpdateEncryptionKeyForRcvMigrationInput.
- Returns UpdateEncryptionKeyForRcvMigrationReply.
### updateprivateendpoint
Updates the name and description of a Rubrik Cloud Vault Azure private
endpoint connection.

- There is a single argument of type UpdateRcvPrivateEndpointInput.
- Returns UpdateRcvPrivateEndpointReply.
### updatetarget
Updates a Rubrik Cloud Vault Azure archival location. For AWS or GCP, use
updateRcvAwsTarget or updateRcvGcpTarget. Values not given are kept,
except the IP allow list and proxy settings, which are replaced: leaving
them out clears them. A lock duration of 0 keeps the current lock
duration.

- There is a single argument of type UpdateRcvTargetInput.
- Returns Target.
