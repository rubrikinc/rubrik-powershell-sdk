### StartAzureCloudAccountOauthInput
Input for initiating authentication of the Azure Cloud Accounts.

- tenantDomainName: System.String
  - Domain name of the Azure Tenant.
- azureCloudType: AzureCloudType
  - Type of Azure Tenant. Possible values: Azure Public Cloud, Azure China
Cloud.
- azureRubrikAppUseCase: AzureRubrikAppUseCase
  - Use case for Azure OAuth flow. Possible values: DEFAULT, AZURE_DEVOPS.
- shouldEnsureDefaultApp: System.Boolean
  - When true, idempotently provisions the DEFAULT Rubrik app before the
OAuth session is created. Set by callers that need the app to exist
(e.g. AAD-only Entra ID onboarding) but don't know whether it was
already created.
- isEntraIdInitiatedOnboarding: System.Boolean
  - Indicates that this OAuth flow is an Entra ID initiated Event Hub
onboarding, which is authorized in the Entra ID data-source domain rather
than the cloud-native domain.
- resource: AzureOauthResource
  - The resource the OAuth flow is being started for. The OAuth session itself
is resource-agnostic; this value selects how the request is authorized.
- workloadId: System.String
  - Rubrik ID of the workload the sign-in is being performed for. Used to scope
authorization of the sign-in to that workload.
