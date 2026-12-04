# New-RscMutationDownload
## Subcommands
### activedirectorysnapshotfromlocation
Starts a job that downloads a domain controller snapshot from an archival or replication location to its Rubrik cluster; track it with activeDirectoryAsyncRequestStatus. Without an SLA Domain the snapshot is kept forever.

- There is a single argument of type DownloadActiveDirectorySnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### anomalydetailscsv
Trigger asynchronous Anomaly Details CSV file download.

- There is a single argument of type DownloadAnomalyDetailsCsvInput.
- Returns DownloadAnomalyDetailsCsvReply.
### cdmtprconfigurationasync
Starts a report of the quorum authorization (two-person rule) settings on every Rubrik cluster connected
to the account. Get the file's link with getDownloadUrl once getUserDownloads shows it ready.

- The cdmtprconfigurationasync subcommand takes no arguments.
- Returns DownloadCdmTprConfigAsyncReply.
### exchangesnapshot
Download exchange database snapshot from archive

Supported in v8.0+
Downloads a Microsoft Exchange database snapshot from the specified archival location.

- There is a single argument of type DownloadExchangeSnapshotInput.
- Returns AsyncRequestStatus.
### exchangesnapshotv2
Download exchange database snapshot from archive

Supported in v9.2+
Downloads a Microsoft Exchange database snapshot from the specified archival location.

- There is a single argument of type DownloadExchangeSnapshotV2Input.
- Returns AsyncRequestStatus.
### file
Starts an asynchronous CSV or PDF download of a saved report or an unsaved
report configuration. Track the file's state with allUserFiles; when it is
ready, get its URL with getDownloadUrl using the returned downloadId.

- There is a single argument of type DownloadReportFileInput.
- Returns AsyncDownloadReply.
### filesetsnapshot
Starts a job that downloads a fileset snapshot from its archival location back to the Rubrik cluster; poll the returned request ID with filesetRequestStatus.

- There is a single argument of type DownloadFilesetSnapshotInput.
- Returns AsyncRequestStatus.
### filesetsnapshotfromlocation
Starts a job that downloads a fileset snapshot from a connected replication target when it is not on this Rubrik cluster. Without an SLA Domain the snapshot is kept forever.

- There is a single argument of type DownloadFilesetSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### filesfromfusioncomputesnapshot
Download files from a FusionCompute virtual machine backup.

- There is a single argument of type DownloadFilesFromFusionComputeSnapshotInput.
- Returns AsyncRequestStatus.
### fromarchivev2
Download Microsoft SQL Server Database snapshot from archival location.

- There is a single argument of type DownloadFromArchiveV2Input.
- Returns AsyncRequestStatus.
### fusioncomputesnapshotfromlocation
Download a snapshot from a remote target

Supported in v9.6+
Initiates a job to download a snapshot from the specified location when the snapshot does not exist locally. The specified location must be a remote target connected to this Rubrik cluster. If no SLA Domain is selected, the snapshot is retained forever.

- There is a single argument of type DownloadFusionComputeSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### objectfilescsv
Schedule a download CSV job for cross object files.

- There is a single argument of type DownloadObjectFilesCsvInput.
- Returns DownloadCsvReply.
### objectslistcsv
Schedule a download CSV job for objects list.

- There is a single argument of type DownloadObjectsListCsvInput.
- Returns DownloadCsvReply.
### openstacksnapshotfromlocation
Download a snapshot from a remote target

Supported in v9.4+
Initiates a job to download a snapshot from the specified location when the snapshot does not exist locally. The specified location has to be a remote target connected to this Rubrik cluster. If no SLA Domain is selected, the snapshot is retained forever.

- There is a single argument of type DownloadOpenstackSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### purestorageprotectiongroupsnapshotfromlocation
Download a Pure Storage protection group snapshot from a remote target to the local cluster.

- There is a single argument of type DownloadPureStorageProtectionGroupSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### reportcsvasync
Deprecated: use downloadFile. Starts an asynchronous CSV download of a saved report; track the file with allUserFiles.

- There is a single argument of type DownloadReportCsvAsyncInput.
- Returns AsyncDownloadReply.
### reportpdfasync
Deprecated: use downloadFile. Starts an asynchronous PDF download of a saved report; track the file with allUserFiles.

- There is a single argument of type DownloadReportPdfAsyncInput.
- Returns AsyncDownloadReply.
### resultscsv
Download file results in CSV format.

- There are 2 arguments.
    - crawlId - System.String: Identifier of the crawl whose file results are downloaded.
    - downloadFilter - DownloadResultsCsvFiltersInput: Filters applied to the file results included in the CSV.
- Returns DownloadResultsCsvReply.
### salesforcearchivedrecords
Initiates an asynchronous job to package archived records for download.

- There is a single argument of type DownloadSalesforceArchivedRecordsInput.
- Returns DownloadSalesforceArchivedRecordsReply.
### salesforcepermissions
Initiates an asynchronous job to export a ZIP report of the specified
permissions (missing or excluded) for the Salesforce organization.

- There is a single argument of type DownloadSalesforcePermissionsInput.
- Returns DownloadSalesforcePermissionsReply.
### saphanasnapshot
Downloads one SAP HANA database snapshot from an archival location to the Rubrik cluster. Returns the async request.

- There is a single argument of type DownloadSapHanaSnapshotInput.
- Returns AsyncRequestStatus.
### saphanasnapshotfromlocation
Downloads a SAP HANA snapshot that is not on the Rubrik cluster from a replication target or archival location; without an SLA Domain the copy is kept forever. Returns the async request.

- There is a single argument of type DownloadSapHanaSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
### saphanasnapshotsforpointintimerecovery
Downloads from archive the latest full snapshot and later log snapshots a SAP HANA database needs to recover to a point in time. Returns the async request.

- There is a single argument of type DownloadSapHanaSnapshotsForPointInTimeRecoveryInput.
- Returns AsyncRequestStatus.
### snapshotresultscsv
Download snapshot policy results in CSV format.

- There are 3 arguments.
    - snappableFid - System.String: Identifier of the object whose snapshot results are downloaded.
    - snapshotFid - System.String: Identifier of the snapshot whose results are downloaded.
    - downloadFilter - DownloadResultsCsvFiltersInput: Filters applied to the snapshot results included in the CSV.
- Returns DownloadCsvReply.
### threathuntcsv
Download threat hunt result in CSV format.

- There is a single argument of type DownloadThreatHuntCsvInput.
- Returns DownloadThreatHuntCsvReply.
### threathuntv2resultscsv
Download the threat hunt v2 results in CSV format.

- There is a single argument of type DownloadThreatHuntV2CsvInput.
- Returns DownloadThreatHuntV2CsvResponse.
### volumegroupsnapshotfiles
Download files from Volume Group snapshot

Supported in v5.0+
Create a download files request.

- There is a single argument of type DownloadVolumeGroupSnapshotFilesInput.
- Returns AsyncRequestStatus.
### volumegroupsnapshotfromlocation
Download a snapshot from a replication target

Supported in v7.0+
Initiates a job to download a snapshot from the specified location when the snapshot does not exist locally. The specified location has to be a replication target connected to this Rubrik cluster. If an SLA Domain is not provided, the snapshot will be retained forever.

- There is a single argument of type DownloadVolumeGroupSnapshotFromLocationInput.
- Returns AsyncRequestStatus.
