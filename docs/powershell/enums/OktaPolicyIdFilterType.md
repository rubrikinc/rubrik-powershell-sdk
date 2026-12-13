### OktaPolicyIdFilterType
ID filter types for Policies (all direct associations - no inclusion rule).

- OKTA_POLICY_USER_ID - Filter by user ID.
- OKTA_POLICY_GROUP_ID - Filter by group ID.
- OKTA_POLICY_APPLICATION_ID - Filter by application ID.
- OKTA_POLICY_NETWORK_ZONE_ID - Filter by network zone ID. No-op until relationship impl is complete.
- OKTA_POLICY_AUTHENTICATOR_ID - Filter by authenticator ID.
- OKTA_POLICY_BEHAVIOR_DETECTION_ID - Filter by behavior detection ID.
- OKTA_POLICY_DEVICE_ASSURANCE_POLICY_ID - Filter by device assurance policy ID. Returns every policy with at least
one rule that links the device assurance policy.
