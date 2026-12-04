### IntuneObjectType
IntuneObjectType specifies the type of an Intune object. The provider
reports many fine-grained type names (e.g. "Windows10CompliancePolicy"),
and the same object can be reported under different names, so they are
grouped into these broad types.

- INTUNE_OBJECT_TYPE_UNSPECIFIED - Unspecified Intune object type.
- INTUNE_OBJECT_TYPE_COMPLIANCE_POLICY - Device compliance policy.
- INTUNE_OBJECT_TYPE_CONFIGURATION_PROFILE - Classic device configuration profile.
- INTUNE_OBJECT_TYPE_SETTINGS_CATALOG_POLICY - Settings catalog policy.
- INTUNE_OBJECT_TYPE_ASSIGNMENT_FILTER - Assignment filter: a rule that narrows the devices an assignment
applies to.
- INTUNE_OBJECT_TYPE_NOTIFICATION_TEMPLATE - Compliance notification message template.
- INTUNE_OBJECT_TYPE_APP_PROTECTION_POLICY - App protection policy.
- INTUNE_OBJECT_TYPE_APP_CONFIGURATION_POLICY - App configuration policy.
- INTUNE_OBJECT_TYPE_MOBILE_APP - Mobile app.
- INTUNE_OBJECT_TYPE_ENROLLMENT_CONFIGURATION - Device enrollment configuration, such as an enrollment limit.
- INTUNE_OBJECT_TYPE_AUTOPILOT_PROFILE - Windows Autopilot deployment profile.
- INTUNE_OBJECT_TYPE_ROLE_DEFINITION - Intune role definition.
- INTUNE_OBJECT_TYPE_SCOPE_TAG - Scope tag.
- INTUNE_OBJECT_TYPE_TERMS_AND_CONDITIONS - Terms and conditions.
- INTUNE_OBJECT_TYPE_MANAGED_DEVICE - Managed device.
- INTUNE_OBJECT_TYPE_ASSIGNMENT - Assignment of a policy, profile or app to users, groups, or devices.
- INTUNE_OBJECT_TYPE_OTHER - Intune object that matches no other Intune object type.
- INTUNE_OBJECT_TYPE_ENDPOINT_SECURITY_POLICY - Endpoint security policy or security baseline.
- INTUNE_OBJECT_TYPE_GROUP_POLICY_CONFIGURATION - Group policy (administrative template) configuration.
- INTUNE_OBJECT_TYPE_SCRIPT - Script run on devices, such as a PowerShell, remediation, or compliance
script.
- INTUNE_OBJECT_TYPE_REUSABLE_SETTING - Reusable setting shared by several policies.
- INTUNE_OBJECT_TYPE_ROLE_ASSIGNMENT - Intune role assignment: gives users or groups an Intune role.
- INTUNE_OBJECT_TYPE_HARDWARE_CONFIGURATION - Hardware (BIOS) configuration.
