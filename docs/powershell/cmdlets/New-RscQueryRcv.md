# New-RscQueryRcv
## Subcommands
### accountentitlement
Rubrik Cloud Vault (RCV) Account entitlement details.

- The accountentitlement subcommand takes no arguments.
- Returns RcvAccountEntitlement.
### accountentitlements
Rubrik Cloud Vault (RCV) account entitlements with their respective order numbers.

- The accountentitlements subcommand takes no arguments.
- Returns AllRcvAccountEntitlements.
### clusterlocations
Lists the Rubrik Cloud Vault archival locations of one Rubrik cluster, sorted by name.

- There are 6 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - cdmClusterUUID - System.String: UUID of the Rubrik cluster whose locations to list.
- Returns RcvLocationBasicInfoConnection.
### customerspecificstring
Returns the account-specific prefix used in the names of the caller's
Rubrik Cloud Vault Azure storage accounts.

- The customerspecificstring subcommand takes no arguments.
- Returns System.String.
### customerzonesdetailslist
Lists the Rubrik Cloud Vault zones and redundancy levels available to the
caller's account. Each entry lists the active Rubrik Cloud Vault archival
location IDs in that zone and the SLA Domain IDs that use them. A location
can appear in more than one zone.

- The customerzonesdetailslist subcommand takes no arguments.
- Returns CustomerRcvZonesDetails.
### entitlementrunways
Returns the projected runway in days for each Rubrik Cloud Vault
entitlement group, identified by tier and redundancy, with current
storage, weekly growth, and forecast freshness.

- There is a single argument of type list of RcvEntitlementGroupQueryInputs.
- Returns list of RcvEntitlementRunways.
### istriggergrstprconfigured
Returns whether a quorum authorization policy covers geo-redundant Rubrik
Cloud Vault failover for the caller's account. The
triggerRcvGrsCustomFailover mutation fails without one.

- The istriggergrstprconfigured subcommand takes no arguments.
- Returns System.Boolean.
### migrationinfo
Returns migration information for a data center archival location that
is being migrated to Rubrik Cloud Vault. Fails if no migration is in
progress.

- There is a single argument of type System.String.
- Returns list of PerLocationMigrationInfos.
### privateendpointconnections
Lists the private endpoint connections of a Rubrik Cloud Vault location.

- There is a single argument of type System.String.
- Returns list of DetailedPrivateEndpointConnections.
### readerownerencryptionkey
Returns the encryption key settings of the owner location of a Rubrik
Cloud Vault reader location: the key type and, for customer-managed keys,
the key vault and key identifiers. Returns no key material. Indicates when
the owner location no longer exists.

- There is a single argument of type QueryRCVReadersOwnerEncryptionKeyInput.
- Returns QueryRCVReadersOwnerEncryptionKeyReply.
### regions
Lists Rubrik Cloud Vault regions for each combination of tier, zone
bundle, redundancy, and cloud (AWS, Azure, or Google Cloud), and the
primary-to-secondary Azure region pairs used for geo-redundant storage.

- There is a single argument of type list of GetRCVRegionsFilters.
- Returns GetRCVRegionsReply.
