### GcpPermissionDetails
GcpPermissionDetails represents a single GCP permission together with the
details about it, such as the use cases explaining why it is needed.

- permission: System.String
  - The GCP permission.
- useCases: list of System.Strings
  - Why the permission is needed. Empty when no reason has been written.
