# New-RscMutationActivitySeries
## Subcommands
### cancel
Requests cancellation of a running activity series on its Rubrik cluster and marks it Canceling; follow it to its final status with activitySeries. Returns true if the request was sent and false on any failure, with no error detail, including when the series is not cancelable or does not exist.

- There is a single argument of type CancelActivitySeriesInput.
- Returns System.Boolean.
### downloadusercsv
Schedule a download CSV job for a user's activity.

- There is a single argument of type DownloadUserActivityCsvInput.
- Returns DownloadCsvReply.
### downloaduserfilecsv
Schedule a download CSV job for user activity on a specific file.

- There is a single argument of type DownloadUserFileActivityCsvInput.
- Returns DownloadCsvReply.
