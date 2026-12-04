# New-RscQueryGcp
## Subcommands
### bigquerydataset
Get details of a GCP BigQuery dataset.

- There is a single argument of type System.String.
- Returns GcpBigQueryDataset.
### bigquerydatasetpointintimerecoverywindow
Point-in-Time (PiT) recovery window of the GCP BigQuery dataset. Refers to
the range of time within which the dataset and its constituents are
available to be recovered at a particular point in time from.

- There is a single argument of type System.String.
- Returns GcpBigQueryDatasetPointInTimeRecoveryWindow.
### bigquerydatasets
List of GCP BigQuery Datasets.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - GcpBigQueryDatasetSortFields: Sort fields for list of GCP BigQuery datasets.
    - sortOrder - SortOrder: Sorts the order of results.
    - bigQueryDatasetFilters - GcpBigQueryDatasetFilters: Filters for list of GCP BigQuery datasets.
- Returns GcpBigQueryDatasetConnection.
### cloudaccountgetproject
Returns the GCP project with the given project ID.

- There is a single argument of type GcpCloudAccountGetProjectReq.
- Returns GcpCloudAccountGetProjectResponse.
### cloudaccountgrantedpermissionsgroups
Returns the permission groups granted on a GCP cloud account for every enabled feature.

- There are 2 arguments.
    - cloudAccountId - System.String: The Rubrik ID of the cloud account.
    - feature - CloudAccountFeature: Optional and ignored: groups for every enabled feature are returned.
- Returns list of CloudAccountFeaturePermissions.
### cloudaccountmissingpermissionsforaddition
Lists the permissions each GCP project is missing before it can be added to Rubrik, for the
current OAuth session.

- There are 2 arguments.
    - sessionId - System.String: Session ID of the current OAuth session.
    - projectIds - list of System.Strings: List of GCP project native IDs.
- Returns list of GcpCloudAccountMissingPermissionsForAdditions.
### cloudaccountprojectsbyfeature
List of GCP projects configured for a feature.

- There are 5 arguments.
    - feature - CloudAccountFeature: A cloud account feature of Rubrik Security Cloud.
    - features - list of CloudAccountFeatures: Cloud account features. Rubrik offers a cloud account feature as part of Rubrik Security Cloud (RSC).
    - projectStatusFilters - list of CloudAccountStatuss: List of project status filters to apply.
    - projectSearchText - System.String: Search text for project name, native ID and number.
    - aggregateFeatures - System.Boolean: Denotes if features are to be aggregated or flattened.
- Returns list of GcpCloudAccountProjectDetails.
### cloudaccountprojectsforoauth
List of GCP projects to add after successful authorization.

- There are 3 arguments.
    - sessionId - System.String: Session ID of the current OAuth session.
    - features - list of CloudAccountFeatures: Cloud account features.
    - checkPermissions - System.Boolean: Specfies whether to check permission of projects required for addition.
- Returns list of GcpCloudAccountProjectForOauths.
### cloudsqlinstance
Returns a Google Cloud SQL instance protected by Rubrik, by its Rubrik ID.

- There is a single argument of type System.String.
- Returns GcpCloudSqlInstance.
### cloudsqlinstances
Lists the Google Cloud SQL instances in the GCP projects added to Rubrik.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortBy - GcpCloudSqlInstanceSortFields: Sort fields for list of GCP Cloud SQL instances.
    - sortOrder - SortOrder: Sorts the order of results.
    - cloudSqlInstanceFilters - GcpCloudSqlInstanceFilters: Filters for list of GCP Cloud SQL instances.
- Returns GcpCloudSqlInstanceConnection.
### exocomputeconfigs
Gets the exocompute configuration for the given project given filters of
cloud account IDs, regions and status.

- There is a single argument of type GcpGetExocomputeConfigsReq.
- Returns GcpGetExocomputeConfigsReply.
### exocomputeprivatecontainerregistry
Returns the Private Container Registry (PCR) registered for the account's
GCP Exocompute project, along with that project's cloud account ID and the
status of the PCR's approved bundle version against the latest one.

- The exocomputeprivatecontainerregistry subcommand takes no arguments.
- Returns GetGcpExocomputePrivateContainerRegistryReply.
### featurepermissionsforcloudaccount
List of permissions required to enable the given feature.

- There is a single argument of type CloudAccountFeature.
- Returns list of GcpPermissions.
### getdefaultcredentialsserviceaccount
Returns the service account corresponding to global credentials. Return empty string if global credentials are absent

- The getdefaultcredentialsserviceaccount subcommand takes no arguments.
- Returns System.String.
### getresourcesetuptemplate
Returns the Terraform template that sets up the resources Rubrik needs in GCP.

- There is a single argument of type GcpGetResourceSetupTemplateReq.
- Returns GcpGetResourceSetupTemplateReply.
### latestpermissionsbypermissionsgroup
Details of all the supported permission groups for the specified features.

- There is a single argument of type list of CloudAccountFeatures.
- Returns list of GcpFeatureWithPermissionGroupss.
### listallprojectsforoauth
Lists the GCP projects the signed-in Google account can add to Rubrik for protection.

- There is a single argument of type GcpListAllProjectsForOauthReq.
- Returns GcpListAllProjectsForOauthReply.
### nativebuckets
List of all GCP buckets available in a GCP project.

- There is a single argument of type System.String.
- Returns list of GcpNativeBuckets.
### nativecloudsqlinstancetiers
Lists the available Cloud SQL instance tiers for a given project and
region.

- There are 4 arguments.
    - projectId - System.String: ID of the Project.
    - region - GcpCloudAccountRegion: The region in which the Cloud SQL instance is to be created.
    - edition - GcpCloudSqlEdition: The edition of the Cloud SQL instance to be created.
    - engineType - GcpCloudSqlEngineType: The database engine type of the Cloud SQL instance to be created.
- Returns list of System.Strings.
### nativecompatiblemachinetypes
List of compatible machine types for instance.

- There are 2 arguments.
    - targetZone - System.String: The zone of the to-be-created instance.
    - snapshotId - System.String: ID of snapshot.
- Returns list of System.Strings.
### nativenetworks
List of networks available in a GCP project along with subnetworks and firewall rules.

- There is a single argument of type System.String.
- Returns list of GcpNativeNetworks.
### nativenetworksbycloudaccountid
Lists the networks in the GCP project of the given cloud account.

- There is a single argument of type System.String.
- Returns list of GcpNetworks.
### nativeprojectswithaccessiblenetworks
List of all the GCP projects with accessible networks in this service project.

- There is a single argument of type System.String.
- Returns list of NetworkHostProjects.
### nativeregions
List of regions available to a GCP project along with zones.

- There is a single argument of type System.String.
- Returns list of GcpNativeRegions.
### nativestoredmachinetypes
Lists the distinct machine types of the GCP instances Rubrik has discovered.

- The nativestoredmachinetypes subcommand takes no arguments.
- Returns list of System.Strings.
### nativestoredmachinetypesinproject
Lists the distinct machine types of the GCP instances Rubrik has discovered in one project.

- There is a single argument of type System.String.
- Returns list of System.Strings.
### nativestorednetworknames
Lists the distinct network names of the GCP instances Rubrik has discovered.

- The nativestorednetworknames subcommand takes no arguments.
- Returns list of System.Strings.
### nativestorednetworknamesinproject
Lists the distinct network names of the GCP instances Rubrik has discovered in one project.

- There is a single argument of type System.String.
- Returns list of System.Strings.
### nativestoredregions
Lists the distinct regions of the GCP instances Rubrik has discovered.

- The nativestoredregions subcommand takes no arguments.
- Returns list of System.Strings.
### nativestoredregionsinproject
Lists the distinct regions of the GCP instances Rubrik has discovered in one project.

- There is a single argument of type System.String.
- Returns list of System.Strings.
### validatepcrserviceaccount
Validates a customer service account for GCP Private Container Registry
registration without changing any state. The reply reports whether the
service account email is well formed and whether the ownership token
proves that the caller controls the service account.

- There is a single argument of type ValidateGcpPcrServiceAccountInput.
- Returns ValidateGcpPcrServiceAccountReply.
