# New-RscMutationNas
## Subcommands
### bulkaddnasshares
Add multiple NAS shares to a NAS System

Supported in v8.1+
This operation adds NAS shares that were not discovered automatically. If the input contains SMB credentials for any share, they are stored but not validated.

- There is a single argument of type BulkAddNasSharesInput.
- Returns BulkAddNasSharesReply.
### bulkdeletenasshares
Delete multiple NAS shares

Supported in v8.1+
Initiates the delete operation for the specified NAS shares.

- There is a single argument of type BulkDeleteNasSharesInput.
- Returns System.String.
### bulkdeletenassystems
Starts deletion of the given NAS systems and returns the status of each asynchronous delete request.

- There is a single argument of type BulkDeleteNasSystemsInput.
- Returns BatchAsyncRequestStatus.
### bulkupdatenasshares
Updates several NAS shares: export point, credentials, change tracking (Isilon changelist, NetApp SnapDiff, Nutanix Changed File Tracking), and the interfaces used for fileset jobs. Returns the updated shares and a connectivity check request for each; updateNasShares changes only change tracking.

- There is a single argument of type BulkUpdateNasSharesInput.
- Returns BulkUpdateNasSharesReply.
### deletenassystem
Starts deletion of a registered NAS system and returns the status of the asynchronous delete request.

- There is a single argument of type DeleteNasSystemInput.
- Returns AsyncRequestStatus.
### hiderevealnasshares
Hide or reveal NAS shares

Supported in v7.0+
Hide individually selected NAS shares by setting the "action" field to "Hide". Reveal selected NAS shares by setting the "action" field to "Reveal".

- There is a single argument of type HideRevealNasSharesInput.
- Returns ResponseSuccess.
### refreshnassystems
Starts rediscovery of the given NAS systems and returns the status of each discovery job.

- There is a single argument of type RefreshNasSystemsInput.
- Returns RefreshNasSystemsReply.
### registernassystem
Register a NAS System

Supported in v7.0+
Register a NAS system such as a NetApp or an Isilon cluster to be protected.

- There is a single argument of type RegisterNasSystemInput.
- Returns RegisterNasSystemReply.
### updatenasshares
Turns change tracking on or off for several NAS shares: Isilon changelist, NetApp SnapDiff, or Nutanix Changed File Tracking. Returns nothing; use bulkUpdateNasShares for other share properties.

- There is a single argument of type UpdateNasSharesInput.
- Returns System.String.
### updatenassystem
Modify the information for a registered NAS system

Supported in v7.0+
Change the hostname that is associated with a NAS system. Update the credentials used to access the vendor-specific APIs.

- There is a single argument of type UpdateNasSystemInput.
- Returns UpdateNasSystemReply.
