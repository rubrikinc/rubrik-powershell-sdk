### TargetMappingQueryFilterField
Target mapping filter field.

- NAME - Filter by target mapping name.
- ARCHIVAL_GROUP_TYPE - Filter by target mapping type.
- ARCHIVAL_LOCATION_TYPE - Filter by target mapping type.
- EXCLUDE_ARCHIVAL_LOCATION_TYPE - Filter by excluding target type.
- CLOUD_ACCOUNT_ID - Filter by cloud account ID.
- ARCHIVAL_GROUP_ID - Filter by target mapping ID.
- CLOUD_NATIVE_USE_CASE - Filter by cloud native use case.
- EXCLUDE_GROUP_TYPE - Filter to exclude group types.
- INCLUDE_INLINE - Filter to include inline groups.
- COMPATIBLE_SNAPPABLE_TYPES - Filter archival groups to only those compatible with the listed
snappable types. text_list values must be SlaObjectType enum names
(e.g. "AWS_EC2_EBS_OBJECT_TYPE"). Groups containing CSE-enabled
archival locations are filtered out when the corresponding UEM
feature flag is not enabled for the snappable types.
- SOURCE_WORKLOAD_CLOUD - Filter by the cloud platform of the source workload associated with
the archival group's template. Accepts a single value.
- CLOUD_NATIVE_LOC_TEMPLATE_TYPE - Filter by the cloudNativeLocTemplateType of the archival group's
template (SOURCE_REGION or SPECIFIC_REGION). Accepts a single value.
- ENCRYPTION_TYPE - Filter by the encryption mode of the archival group's template.
text_list values must be TargetEncryptionTypeEnum
(datalocservice.enums.EncryptionType) names, e.g. "SSE_DEFAULT_PMK".
A group matches when its template's encryption type is any of the
values. Groups without a cloud template never match.
