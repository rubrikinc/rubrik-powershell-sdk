### ValidateAzureDevOpsProjectNameReply
Reply message for the API returning validation result for Azure DevOps
project name.

- isValid: System.Boolean
  - Whether the name can be used for a new project in the organization.
- errorMessage: System.String
  - Why the name cannot be used. Empty when isValid is true.
- errorReason: AzureDevOpsProjectNameValidationErrorReason
  - Category of the reason the name cannot be used. Not set when isValid
is true.
