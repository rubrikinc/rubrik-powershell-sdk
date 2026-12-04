### GetMissingPermissionsInput
Input to retrieve missing permissions for specified cloud account IDs.

- cloudVendor: CloudVendor
  - Cloud provider type.
- cloudAccountIds: list of System.Strings
  - Cloud account IDs for which the missing permissions are to be retrieved.
- params: GetMissingPermissionsParams
  - Authentication workflow-specific parameters for retrieving missing permissions.
