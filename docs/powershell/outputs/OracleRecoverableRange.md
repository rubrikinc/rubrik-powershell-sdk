### OracleRecoverableRange
Supported in v5.0+

- beginTime: DateTime
  - Supported in v5.0+
- dbSnapshotSummaries: list of OracleDbSnapshotSummarys
  - Required. Supported in v5.0+
Database snapshots that fall within the recoverable range.
- endTime: DateTime
  - Supported in v5.0+
- status: System.String
  - Required. Supported in v5.0+
- zeroRpoEndTime: DateTime
  - End of the Zero RPO tail that continues this range. Set only on the last range while Zero RPO protection is active.
