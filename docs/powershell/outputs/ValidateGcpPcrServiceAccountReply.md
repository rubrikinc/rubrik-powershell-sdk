### ValidateGcpPcrServiceAccountReply
Result of validating a customer service account for GCP Private Container Registry registration.

- isValid: System.Boolean
  - Specifies whether the service account passed every check and can be registered.
- failureReason: GcpPcrServiceAccountValidationFailure
  - The first check that the service account failed. SA_VALIDATION_FAILURE_NONE when the service account is valid.
