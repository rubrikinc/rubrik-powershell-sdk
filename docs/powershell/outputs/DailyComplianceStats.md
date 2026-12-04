### DailyComplianceStats
Daily compliance statistics.

- date: DateTime
  - The date for which these compliance statistics apply.
The time component is truncated to 00:00:00 for daily aggregation.
- counts: list of ComplianceFrequencys
  - List of compliance status counts for this date. Each entry is the
count of objects in one compliance state.
