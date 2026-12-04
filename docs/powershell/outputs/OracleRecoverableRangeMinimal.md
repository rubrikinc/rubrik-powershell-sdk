### OracleRecoverableRangeMinimal
Recoverable range for an Oracle database object.

- beginTime: DateTime
  - Start time of the Oracle recoverable range.
- endTime: DateTime
  - End time of the Oracle recoverable range.
- dbSnapshotSummaries: list of BasicOracleSnapshotSummarys
  - List of Oracle database snapshot summaries.
- zeroRpoEndTime: DateTime
  - End of the Zero RPO tail that continues this range. Set only on the last range while Zero RPO protection is active.
