### M365ConfigsWorkloadStats
Activity and backup stats of one workload of an M365 Configs organization.

- id: System.String
  - Rubrik ID of the workload.
- workload: M365ConfigWorkload
  - The workload.
- activityCount: System.Int64
  - Number of configuration changes recorded for the workload in the last
24 hours.
- lastBackupTime: DateTime
  - Completion time of the latest successful backup of the workload. Null
until the first backup succeeds.
