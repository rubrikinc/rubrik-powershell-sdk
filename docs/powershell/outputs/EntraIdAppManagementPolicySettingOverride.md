### EntraIdAppManagementPolicySettingOverride
An application management policy setting override replaces the tenant default for an app registration or enterprise app.

- id: System.String
  - Identifier of the application management policy setting override.
- policySettingId: System.String
  - Identifier of the application management policy setting that the override applies to.
- objectId: System.String
  - Object ID of the app registration or enterprise app that has the override.
- objectName: System.String
  - Display name of the app registration or enterprise app. It is empty if no name is available.
- objectType: AzureAdObjectType
  - Whether the override applies to an app registration or an enterprise app.
- appId: System.String
  - Application ID of the app registration or enterprise app. It is empty if the ID is not available.
