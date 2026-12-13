### DataViewTypeEnum
All reporting table schemas.

- MONITORING_IN_PROGRESS - Monitoring in progress database schema.
- MONITORING_FAILED - Monitoring failed database schema.
- MONITORING_COMPLETED - Monitoring completed database schema.
- MONITORING_SCHEDULED - Monitoring scheduled database schema.
- MONITORING_CANCELED - Monitoring cancelled database schema.
- MONITORING_ALL - Monitoring all table database schema.
- MONITORING_RETRYABLE_FAILED - Monitoring retryable failed database schema.
- MONITORING_RETRYABLE_CANCELED - Monitoring retryable cancelled database schema.
- BACKUP_COMPLIANCE - Backup compliance database schema.
- INDEXING - Indexing database schema.
- OBJECT_AUDIT_LIST - Legacy object audit list database schema.
- OBJECT_AUDIT_DETAIL - Legacy object audit detail database schema.
- SLA_AUDIT_LIST - The DataView, which queries the user_audits database table, lists the latest SLA
audits for each SLA Domain in the NG Alpha report framework.
- SLA_AUDIT_DETAIL - The DataView, which queries the user_audits database table, lists all SLA audits
for the single SLA Domain in the NG Alpha report framework.
- MONITORING_TASK_COUNT_TIME_SERIES - Monitoring task count over time.
- SLA_COMPLIANCE - Sla Compliance.
- CDM_UPGRADES - Cdm upgrades.
- PROTECTION_TASK_DETAILS - Legacy protection task details database schema.
- TASK_DETAILS - Specifies the Protection Task Detail report information.
- GLOBAL_OBJECT - Global object database table schema.
- GLOBAL_OBJECT_SUMMARY_DAILY - Global object summary daily database table schema.
- GLOBAL_OBJECT_SUMMARY_MONTHLY - Global object summary monthly database table schema.
- LATEST_GLOBAL_OBJECTS - LatestGlobalObjects database view schema.
- THREAT_MONITORING_LIST - Specifies the Threat Monitoring report list information.
- THREAT_MONITORING_SNAPSHOT_RESULTS - Specifies the Threat Monitoring snapshot result information.
- SLA_AUDIT_LIST_NG - Specifies the latest audit information for each SLA Domain.
- SLA_AUDIT_DETAIL_NG - Specifies all audit information for the single SLA Domain.
- OBJECT_PROTECTION_AUDIT_LIST - The DataView type, which queries `object_protection_log` DB table, list
the latest object audits about SOURCE_CLUSTER_REFRESH user
action for all snappable in the NG report framework.
Specifies the latest protection audit information for each protected workload.
- OBJECT_PROTECTION_AUDIT_LIST_EXPORT - The file exported DataView type of OBJECT_PROTECTION_AUDIT_LIST.
It queries `object_protection_log` DB table, list all object audits
about SOURCE_CLUSTER_REFRESH user action in the NG report framework.
Specifies the protection audit information for all protected workloads.
- OBJECT_PROTECTION_AUDIT_DETAIL - The DataView type, which queries `object_protection_log` DB table, list
all object audits about SOURCE_CLUSTER_REFRESH user action for the
specific snappable in the NG report framework.
Specifies all protection audit information for the single protected workload.
- QAUTH_OBJECTS - Specifies the database schema for QAuth objects.
- QAUTH_ROLES - Specifies the database schema for QAuth roles.
- OBJECT_BACKUP_TASK_SUMMARY - Specifies the database schema for the object backup task summary.
- AUDIT_LIST - Specifies the database schema for audits.
- ANOMALIES - Specifies the Readable Snapshots report information.
- NF_ANOMALIES - Specifies the Unreadable Objects report information.
- CLUSTERS - Clusters database table schema.
- ACTIVITY_SERIES - Specifies the Events report information.
- EVENT_SERIES - Specifies the Events report information.
- BACKUP_STRIKES - Specifies the backup strikes information.
- DATAGOV_TIMELINE - Specifies Rubrik DSPM information for a given workload over time.
- SERVICE_ACCOUNT - Specifies the database schema for service account.
- SSO_GROUP - Specifies the database schema for SSO groups.
- ROLE_LIST - Specifies the roles information.
- USERS - Specifies the Users report information.
- IDENTITY_RISKS - Specifies the Identity Risks report information.
- BACKUP_STRIKES_V2 - Specifies the backup strikes information.
- ACTIVE_DIRECTORY_FOREST_RECOVERY - Specifies the Active Directory forest recovery report information.
- LOG_TASKS - Specifies the Log Tasks Report information.
- THREAT_MONITORING_COMPLIANCE - Specifies the Threat Monitoring compliance information.
- IDENTITY_ACTIVITY - Specifies the Identity Activity report information.
- OBJECT_CAPACITY - Specifies the Object Capacity report information using fact table.
- THREAT_MONITORING_MATCHES - Specifies the threat monitoring match-level information.
- OBJECT_COMPLIANCE - Specifies the Object Compliance report information using fact table.
- DISK_REPORT - Specifies the Disk Report information.
- OBJECT_CAPACITY_OVER_TIME_DAILY - Specifies the Object Capacity Over Time report information using daily summary fact table.
- OBJECT_CAPACITY_OVER_TIME_MONTHLY - Specifies the Object Capacity Over Time report information using monthly summary fact table.
- OBJECT_CAPACITY_OVER_TIME_HOURLY - Specifies the Object Capacity Over Time report information using hourly fact table.
- VSPHERE_VM_EXCLUDED_DISKS - Specifies the vSphere virtual machine excluded disks report information.
- ALLOWED_HITS - Specifies the allowed hits report information for DSPM.
- CLOUD_OVERLAP_OBJECTS - Specifies the Cloud Overlap Objects report information.
- ANOMALY_DETECTION_COMPLIANCE - Anomaly detection compliance report information.
- SIGNIN_LOGS - Specifies the sign-in logs report information.
- CONSOLIDATED_LICENSE_USAGE - Consolidated per-child-account license usage report information.
- IDENTITY_SEGMENTATION_AUDIT - Specifies the Entra identity-segmentation audit report information:
per-user licensing classification for a selected month.
- CLOUD_COST_DAILY - Cloud cost daily report -- raw daily costs per cloud account.
- CLOUD_COST_MONTHLY - Cloud cost monthly report -- aggregated monthly costs per cloud account.
- IDENTITY_INVENTORY - Specifies the Identity Inventory report information.
- MONITORING_PAUSED - Specifies the monitoring paused jobs report information.
- LOG_TASKS_INSTANCE - Specifies the log tasks report data with one row per log task.
- OBJECT_CAPACITY_BY_ARCHIVAL_LOCATION - Specifies the per-(object, archival location) report information.
