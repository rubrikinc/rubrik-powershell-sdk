# New-RscMutationReport
## Subcommands
### createpolaris
Creates a saved report from a report type, room, charts, table, filters,
and sort order.

- There is a single argument of type CreatePolarisReportInput.
- Returns CreatePolarisReportReply.
### createscheduled
Create a scheduled report.

- There is a single argument of type CreateScheduledReportInput.
- Returns CreateScheduledReportReply.
### deletecustom
Delete a custom report.

- There is a single argument of type DeleteCustomReportInput.
- Returns System.String.
### deletescheduledreport
Delete a scheduled report.

- There is a single argument of type DeleteScheduledReportInput.
- Returns System.String.
### generaterecovery
Starts generating a PDF report for one recovery and returns its reportId.
Poll recoveryReport with that ID until the status is ACTIVE or
GENERATION_FAILED; when it is ACTIVE, download the report from reportUrl.

- There is a single argument of type GenerateRecoveryReportInput.
- Returns GenerateRecoveryReportReply.
### sendpdf
DHRC PDF report generation.

- There is a single argument of type SendPdfReportInput.
- Returns SendPdfReportReply.
### sendscheduledreportasync
Send a scheduled report now asynchronously via email.

- There is a single argument of type SendScheduledReportAsyncInput.
- Returns AsyncDownloadReply.
### startclustermigrationjob
Starts a job that migrates reports from a Rubrik cluster to Rubrik Security
Cloud and returns its taskchain ID. Follow progress with
clusterReportMigrationJobStatus.

- There is a single argument of type StartClusterReportMigrationJobInput.
- Returns StartClusterReportMigrationJobReply.
### updatedatabaselogingpropertiesforcluster
Update the database log backup report properties

Supported in v5.3+
Update the properties for the database (SQL and Oracle) log backup delay email notification creation. The properties are logDelayThresholdInMin and logDelayNotificationFrequencyInMin.

- There is a single argument of type UpdateDatabaseLogReportingPropertiesForClusterInput.
- Returns DbLogReportProperties.
### updatepolaris
Update the configuration of a report.

- There is a single argument of type UpdatePolarisReportInput.
- Returns System.String.
### updatescheduledreport
Update a scheduled report.

- There is a single argument of type UpdateScheduledReportInput.
- Returns UpdateScheduledReportReply.
