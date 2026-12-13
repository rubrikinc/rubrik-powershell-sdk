### FilterTypeEnum
All filter types in the reporting table.

- SEARCH - Input search filter.
- SINGLE_SELECT - Single option filter.
- MULTI_SELECT - Multiple options filter.
- DATE_RANGE - Date range picker filter.
- SLA_COMPLIANCE_RANGE - Compliance range picker filter.
- CLUSTER_FILTER - Cluster UUID filter.
- SLA_DOMAIN - SLA domain ID filter.
- ORGANIZATION - Organization filter.
- OBJECT_FID - Object FID filter.
- AUDIT_OBJECT_TYPE - Audit object type filter.
- OBJECT_LOCATION - Object location filter.
- EVENT_OBJECT_TYPE - Event object type filter. A custom object type filter for events, required
because certain event object types are not exposed and others are hidden
behind feature flags.
- EVENT_TYPE - Event type filter.
- ROLE - Role filter.
- POLICY_ID - Policy ID filter. A custom policy ID filter for DSPM policies.
- DATE_SELECT - Single date picker filter.
- SSO_GROUP_FILTER - SSO group filter.
- SYSTEM_TAG_FILTER - System tag filter.
- AD_FOREST_NAME - Active Directory Forest name filter.
- INSTANCE - Instance filter. Used in SaaS application compliance reports to filter
data by specific SaaS app instances.
- CLOUD_ACCOUNT - Cloud account filter. Its options are calculated similarly to
SYSTEM_TAG_FILTER.
- IDENTITY_ACTIVITY_ACTOR - Identity Activity actor filter.
- IDENTITY_ACTIVITY_TARGET - Identity Activity target filter.
- IDENTITY_ACTIVITY_CHANGED_ATTRIBUTE - Identity Activity changed attribute filter.
- IDENTITY_ACTIVITY_SOURCE - Identity Activity source filter.
- IDENTITY_ACTIVITY_SOURCE_DC - Identity Activity source DC filter.
- NODE_FILTER - Node filter.
- ADVANCED_FILTER - Advanced filter with operator support (IN, NOT_IN, CONTAINS, NOT_CONTAINS).
This filter type supports runtime operator selection for flexible querying.
- IDENTITY_ACTIVITY_ACTION - Identity Activity action (title) filter.
- IDENTITY_ACTIVITY_TARGET_ENTITY_TYPE - Identity Activity target entity type filter.
- IDENTITY_RISK_SOURCE_DC - Identity Risk source DC filter.
- SIGNIN_LOGS_USER_SID - Sign-in Logs user SID filter.
- SIGNIN_LOGS_TENANT - Sign-in Logs tenant filter.
- SIGNIN_LOGS_APPLICATION - Sign-in Logs application name filter.
- SIGNIN_LOGS_IP_ADDRESS - Sign-in Logs IP address filter.
- SIGNIN_LOGS_LOCATION - Sign-in Logs location filter.
- SIGNIN_LOGS_DISPLAY_NAME - Sign-in Logs display name filter.
- SIGNIN_LOGS_USER_ID - Sign-in Logs user ID filter.
- SIGNIN_LOGS_ERROR_CODE - Sign-in Logs error code filter.
- SIGNIN_LOGS_LOGON_TYPE - Sign-in Logs logon type filter.
- SIGNIN_LOGS_DEVICE_NAME - Sign-in Logs device name filter.
- SIGNIN_LOGS_RESOURCE_NAME - Sign-in Logs resource name filter.
- SIGNIN_LOGS_PROCESS_NAME - Sign-in Logs process name filter.
- SIGNIN_LOGS_AUTHENTICATION_METHOD - Sign-in Logs authentication method filter.
- SIGNIN_LOGS_MFA_STATUS - Sign-in Logs MFA status filter.
- SIGNIN_LOGS_EVENT_ID - Sign-in Logs event ID filter.
- USER - Filter by Users.
- PAUSED_OBJECT_TYPE - Filter by paused object type.
- IDENTITY_ACTIVITY_ACTOR_IP_ADDRESS - Identity Activity actor IP address filter. Options are retrieved dynamically
via the activityFilterValues query.
- IDENTITY_INVENTORY_SOURCE - Identity Inventory Source filter (domain). Options are retrieved
dynamically via the principalEntities query.
- IDENTITY_INVENTORY_DEPARTMENT - Identity Inventory Department filter. Options are retrieved dynamically
via the principalDepartments query.
- IDENTITY_INVENTORY_DATA_TYPE - Identity Inventory Data Type filter. Options are retrieved dynamically
via the analyzerUsages query.
- GROUP_MEMBERSHIP_MEMBER_OF - Filter by group that a principal is a member of.
- GROUP_MEMBERSHIP_MEMBER - Filter by group membership member (principal).
- GROUP_MEMBERSHIP_MEMBER_OF_DOMAIN - Filter by domain of the group that a principal is a member of.
- GROUP_MEMBERSHIP_MEMBER_DOMAIN - Filter by group membership member domain.
- RESOURCE_GROUP_FILTER - Filter for Azure resource group. Applies to Azure VMs and Managed Disks.
- CDM_ROLE - CDM User Report role filter. Options are populated dynamically based on
the roles assigned to CDM users.
- CLOUD_COST_ACCOUNT_FILTER - Cloud Cost report account filter. Its values are "<native account
ID>|<cloud type>" and its options come from the cloudCostAccounts query.
- CLOUD_COST_RESOURCE_GROUP_FILTER - Cloud Cost report resource group filter. Its values are "<subscription
native ID>|<resource group name>"; a bare resource group name selects that
name in every subscription. Its options come from the
cloudCostResourceGroups query.
- ANOMALY_DATE_RANGE - Blast Radius anomaly detection period.
- BLAST_RADIUS_DATA_TYPE - Blast Radius data type filter. Options are retrieved dynamically from the
account's data types.
- BLAST_RADIUS_OBJECT - Blast Radius object filter. Options are retrieved dynamically from the
account's objects.
- ARCHIVAL_LOCATION - Archival location filter of the Object Capacity by Archival Location
report. Values are archival location IDs; options come from the
GetReportArchivalLocations RPC.
- UNRECOGNIZED - The value of this enum was not recognized by the API.
