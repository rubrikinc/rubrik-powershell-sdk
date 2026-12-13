### EntraIdPermissionGrantPolicy
An app consent policy specifies when an app's requested permissions can be approved.

- id: System.String
  - Identifier of the app consent policy.
- displayName: System.String
  - Name of the app consent policy as shown in Entra ID.
- isBuiltIn: System.Boolean
  - True for a built-in policy provided by Microsoft and false for a custom policy.
- resourceScopeType: EntraIdConsentPolicyScope
  - Kind of resource to which the policy applies.
