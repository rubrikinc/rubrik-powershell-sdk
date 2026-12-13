### OktaGroupPushMapping
Represents an Okta Group Push Mapping backed up from a tenant snapshot.

- id: System.String
  - The Okta-assigned mapping ID.
- status: OktaGroupPushSyncStatus
  - The sync status of the group push mapping.
- oktaGroupName: System.String
  - The name of the source Okta group being pushed.
- targetAppGroupName: System.String
  - The name of the target application group.
