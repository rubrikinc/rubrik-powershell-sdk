### EntraIdPermissionGrantPolicyCondition
An app consent policy rule identifies which requests the policy includes or excludes based on the client app and resource API.

- id: System.String
  - Identifier of the app consent policy rule.
- policyId: System.String
  - Identifier of the app consent policy that contains the rule.
- kind: EntraIdConsentConditionKind
  - Whether the rule includes or excludes matching consent requests.
- clientAppId: System.String
  - Application ID of the client app. It is empty if the rule matches any client app.
- clientServicePrincipalId: System.String
  - Service principal ID of the client app in the tenant. It is empty if the rule matches any client app or the app has no service principal in the tenant.
- clientServicePrincipalName: System.String
  - Display name of the client service principal. It is empty if no name is available.
- resourceAppId: System.String
  - Application ID of the resource API. It is empty if the rule matches any resource API.
- resourceServicePrincipalId: System.String
  - Service principal ID of the resource API in the tenant. It is empty if the rule matches any resource API or the API has no service principal in the tenant.
- resourceServicePrincipalName: System.String
  - Display name of the resource service principal. It is empty if no name is available.
