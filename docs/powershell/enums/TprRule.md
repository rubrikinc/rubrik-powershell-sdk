### TprRule
The different TPR rules.

- TPR_RULE_UNSPECIFIED - The TPR rule is unspecified.
- DISABLE_GLOBAL_TOTP - The TPR rule is disbling global totp.
- DISABLE_TPR - The TPR rule is disabling TPR.
- SLA_ASSIGNMENT - The TPR rule is for SLA Assignment.
- RETENTION_LOCK_SLA - The TPR rule is for retention lock SLA.
- RETENTION_LOCK_OBJECT - The TPR rule is for retention lock objects.
- EDIT_SLA - The TPR rule is for editing an SLA.
- PAUSE_SLA - The TPR rule is for pausing an SLA.
- PAUSE_CLUSTER - The TPR rule is for pausing cluster.
- DELETE_SNAPSHOT - The TPR rule is for deleting snapshots.
- LEGAL_HOLD - The TPR rule is for legal holds.
- ASSIGN_TPR_ROLE - The TPR rule is for assigning TPR roles to a user.
- EDIT_TPR_ROLE - The TPR rule is for updating a TPR role that has been assigned to a user.
- DELETE_TPR_ROLE - The TPR rule is for deleting a TPR role.
- REVOKE_TPR_ROLE - The TPR rule is for revoking a TPR role from a user.
- RESET_USER_TOTP_CONFIG - The TPR rule is for resetting MFA for a TPR user.
- EDIT_TPR_POLICY - The TPR rule is for editing a TPR policy.
- DELETE_TPR_POLICY - The TPR rule is for deleting a TPR policy.
- UNLOCK_TPR_USER - The TPR rule is for unlocking a TPR user that has been locked.
- DELETE_TPR_USER - The TPR rule is for deleting a TPR user.
- REMOVE_CLUSTER_NODE - The TPR rule is for removing cluster nodes.
- PAUSE_RESUME_RCV - The TPR rule is for pausing and resuming RCV locations.
- ENABLE_DISABLE_RCV - The TPR rule is for enabling and disabling RCV locations.
- DELETE_RCV - The TPR rule is for deleting RCV locations.
- MODIFY_AIR_GAPPED_STATUS - The TPR rule for updating air gapped status of cluster.
- REPLACE_CLUSTER_NODE - The TPR rule is for replacing a cluster node.
- TRIGGER_RCV_CUSTOM_FAIL_OVER - The TPR rule for triggering custom failover on the RCV location.
- EDIT_TPR_CONFIG - The TPR rule for editing any QAuth configuration.
- RESET_USER_PASSKEYS - Quorum authorization is required for resetting passkeys for a QAuth user.
- DELETE_DATA_SOURCE - Quorum authorization is required for deleting data sources.
- DELETE_REPLICATION_PAIR - Quorum authorization is required for deleting a replication pair.
- PAUSE_REPLICATION - Quorum authorization is required to pause replication.
- EDIT_REPLICATION_PAIR - Quorum authorization is required for editing a replication pair.
- DELETE_CLOUD_ACCOUNTS - Quorum authorization is required for deleting cloud accounts.
- DELETE_CLOUD_ARCHIVAL_LOCATION - Quorum authorization is required to delete a cloud archival location.
- MODIFY_PAM_INTEGRATION - The TPR rule for modifying PAM configuration.
- REMOVE_CLUSTER - The TPR rule for removing a cluster.
- MANAGE_SECURITY_SETTINGS - The TPR rule for managing platform security settings.
- EDIT_BACKUP_OBJECT - Quorum authorization is required for editing any backup object related
configuration.
- DELETE_BACKUP_OBJECT - Quorum authorization is required for deleting any backup object or its
related configuration.
- EXCLUDE_DISK - The TPR rule is for excluding disks from snapshots.
- OBJECT_PROTECTION_PAUSE - TPR rule to apply Object level Protection Pause.
- RESTORE_SERVICE_ACCOUNT_TPR_EXEMPTION - Quorum authorization is required to restore a service account's
quorum authorization exemption.
- MANAGE_CUSTOM_CERTIFICATES - Quorum authorization is required for managing custom (trust store)
certificates: add, update, delete.
- RCV_BACKUP_TO_ARCHIVE_CONVERSION - The TPR rule for converting an Azure Rubrik Cloud Vault (RCV) location's
backup tier to the archive tier.
- EDIT_TPR_BREAK_GLASS_CONFIG - Quorum authorization is required to edit the break-glass access
configuration.
- OBJECT_BACKUP_WINDOW_CHANGE - Quorum authorization is required for changing the object-level backup
window override (enabling, turning off, or editing the per-object backup
window).
- MANAGE_ENCRYPTION_SETTINGS - The TPR rule for managing encryption settings (Rubrik cluster key rotation and
archival location rekey).
- DELETE_PHYSICAL_HOST - Quorum authorization is required for deleting a physical host.
- MANAGE_COPY_SCHEDULE - Quorum authorization is required to update a NAS Cloud Direct copy
schedule.
- ASSIGN_COPY_SCHEDULE - Quorum authorization is required to assign or unassign NAS Cloud Direct
copy-schedule source shares.
- RESTORE_AD_FOREST - Quorum authorization is required for restoring an Active Directory forest.
- RESTORE_AD_DOMAIN_CONTROLLER - Quorum authorization is required for restoring an Active Directory domain controller snapshot.
- RESTORE_AD_OBJECTS - Quorum authorization is required for granular restore of Active Directory objects.
- IDENTITY_RESILIENCE_REVERT - Quorum authorization is required for Identity Resilience revert actions (manual activity log reverts and automated alert rule reverts).
- RESTORE_IN_PLACE - Quorum authorization is required for restoring a workload over its
original location.
- RESTORE_TO_NEW_LOCATION - Quorum authorization is required for restoring a workload to a location
other than its original one.
- RESTORE_EXPORT - Quorum authorization is required for exporting a workload as a new object.
- RESTORE_LIVE_MOUNT - Quorum authorization is required for live mounting or instantly
recovering a workload.
- RESTORE_DOWNLOAD - Quorum authorization is required for downloading workload data or files.
