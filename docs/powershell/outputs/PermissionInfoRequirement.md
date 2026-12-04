### PermissionInfoRequirement
Permissions with object details and required operations.

- objectFid: System.String
  - Identifier of the object requiring permission.
- objectName: System.String
  - Name of the object requiring permission.
- objectType: System.String
  - Type of the object requiring permission.
- rbacOperationName: Operation
  - Operations defined in the RBAC system.
- rbacSpecialCase: RbacSpecialCase
  - Special cases that require custom RBAC validation.
