### AddAzureCloudAccountExocomputeConfigurationsInput
Input for adding Exocompute configurations for an Azure Cloud Account.

- cloudAccountId: System.String
  - Rubrik ID of the Azure Cloud Account.
- azureExocomputeRegionConfigs: list of AzureExocomputeAddConfigInputTypes
  - Exocompute region configurations.
- triggerHealthCheck: System.Boolean
  - Runs health check with the exocompute configuration.
- optionalHealthChecks: OptionalHealthChecksInput
  - OptionalHealthChecks contains user Input for optional health checks that
needs to be run.
