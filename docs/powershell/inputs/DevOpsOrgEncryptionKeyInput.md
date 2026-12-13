### DevOpsOrgEncryptionKeyInput
Customer-managed encryption key for one organization of a bulk Azure
DevOps onboarding request.

- organizationNativeId: System.String
  - Azure DevOps organization native identifier. Must match one of the
organization native identifiers of the request.
- encryptionKey: DevOpsEncryptionKeyInput
  - Customer-managed encryption key for this organization.
