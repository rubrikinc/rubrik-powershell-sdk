### RecoverOktaTenantInput
Input message for the recoverOktaTenant operation.

- snapshotId: System.String
  - The ID of the snapshot from which to recover the tenant.
- userIds: list of System.Strings
  - List of user IDs to recover. If empty, all users will be recovered.
- groupIds: list of System.Strings
  - List of group IDs to recover. If empty, all groups will be recovered.
- applicationIds: list of System.Strings
  - List of application IDs to recover. If empty, all applications will be recovered.
- policyIds: list of System.Strings
  - List of policy IDs to recover. If empty, all policies will be recovered.
- dependentUserIds: list of System.Strings
  - List of dependent user IDs to recover along with selected objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- dependentGroupIds: list of System.Strings
  - List of dependent group IDs to recover along with selected objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- dependentApplicationIds: list of System.Strings
  - List of dependent application IDs to recover along with selected objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- dependentPolicyIds: list of System.Strings
  - List of dependent policy IDs to recover along with selected objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- networkZoneIds: list of System.Strings
  - List of network zone IDs to explicitly recover.
- dependentNetworkZoneIds: list of System.Strings
  - List of dependent network zone IDs to recover as dependencies of
selected policies.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- authServerIds: list of System.Strings
  - List of authorization server IDs to explicitly recover. If empty, all
authorization servers will be recovered.
- identityProviderIds: list of System.Strings
  - List of identity provider IDs to explicitly recover.
- dependentIdentityProviderIds: list of System.Strings
  - List of dependent identity provider IDs to recover as dependencies of
selected policies (e.g. IdP Discovery routing rules).
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- recoveryType: OktaRecoveryType
  - Recovery type specifying the scope of objects to recover.
- multivaluedPropertiesBehavior: OktaMultivaluedPropertiesBehavior
  - Behavior for handling multivalued object properties during recovery.
- passwordResetStrategy: OktaPasswordResetStrategy
  - Password reset strategy for handling user passwords during recovery.
- userPasswordMappings: list of OktaUserPasswordMappings
  - User ID to password mappings for manual password entry.
Only used when password_reset_strategy is MANUALLY_ENTER.
- resetAllAuthenticators: System.Boolean
  - Whether to reset all authenticators for recovered users.
When true, all authenticators (MFA factors) will be removed from recovered users,
requiring them to re-enroll their authentication methods.
- destinationOrgId: System.String
  - RSC org ID of the destination Okta tenant for cross-tenant recovery.
- stagedUserRecoveryStrategy: OktaStagedUserRecoveryStrategy
  - Recovery strategy for handling staged users during recovery.
- groupRuleIds: list of System.Strings
  - List of group rule IDs to recover.
- workflowIds: list of System.Strings
  - List of workflow IDs to recover. If empty, all workflows will be recovered.
- eventHookIds: list of System.Strings
  - List of event hook IDs to explicitly recover.
- inlineHookIds: list of System.Strings
  - List of inline hook IDs to explicitly recover.
- dependentEventHookIds: list of System.Strings
  - List of dependent event hook IDs to recover as dependencies of selected
objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- dependentInlineHookIds: list of System.Strings
  - List of dependent inline hook IDs to recover as dependencies of selected
objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- shouldKeepLiveAuthConfig: System.Boolean
  - When true, preserves the live authentication config on restore instead of
overwriting with the snapshot's. Default false = restore auth from
snapshot. Any Okta object type that needs live-auth preservation can
consume this flag.
- memberRestoreGroups: list of OktaGroupMemberRestoreInputs
  - Groups whose snapshot membership should be reconstituted during group
restore (create missing members, refresh drifted ones, add to the group).
- authenticatorIds: list of System.Strings
  - List of authenticator IDs to explicitly recover.
- dependentAuthenticatorIds: list of System.Strings
  - List of dependent authenticator IDs to recover as dependencies of selected
objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- adminRoleIds: list of System.Strings
  - IDs of the custom admin roles to recover, as OktaAdminRole.id returns them.
Standard roles are sent apart, by role type.
- resourceSetIds: list of System.Strings
  - List of resource set IDs to explicitly recover.
- behaviorDetectionIds: list of System.Strings
  - List of behavior detection IDs to explicitly recover. A behavior detection
has no dependents of its own.
- dependentBehaviorDetectionIds: list of System.Strings
  - List of dependent behavior detection IDs to recover as dependencies of
selected objects.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- generalSecuritySettingIds: list of System.Strings
  - IDs of the general security settings to recover, taken from
OktaGeneralSecuritySetting.id. Each setting is recovered at most once, and
an empty list recovers none of them.
- linkedObjectIds: list of System.Strings
  - Linked-object definitions to recover, by primary name. A missing
definition is created; a live one is left as it is.
- generalSecuritySettingTypes: list of System.Strings
  - Ignored. Accepted only so that clients generated before the field was
renamed, which still send it as null, pass input validation.
- deviceAssurancePolicyIds: list of System.Strings
  - List of device assurance policy IDs to explicitly recover.
- dependentDeviceAssurancePolicyIds: list of System.Strings
  - List of dependent device assurance policy IDs to recover as dependencies
of selected objects, such as the policy rules that link them.
Used when recovery_type is RECOVER_SELECTED_WITH_DEPENDENTS_AND_RELATIONSHIPS.
- userTypeIds: list of System.Strings
  - IDs of the user types to recover, as OktaUserSchema.id returns them. Each
user type is recovered with its user schema.
- groupSchemaIds: list of System.Strings
  - IDs of the group schema rows to recover, as OktaGroupSchema.id returns
them. The org has one group schema, so the list holds at most its one id.
- appSchemaIds: list of System.Strings
  - IDs of the app and IdP schema rows to recover, each `{app id}:schema`.
- standardAdminRoleTypes: list of System.Strings
  - Standard admin roles to recover, by role type, such as SUPER_ADMIN, which
is the OktaAdminRole.id of a standard role. Each role is recovered for
every holder the snapshot records for it.
