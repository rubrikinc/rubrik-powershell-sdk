### OktaUser
User information.

- id: System.String
  - The user's ID.
- status: OktaUserStatus
  - The user's status.
- profile: OktaUserProfile
  - The user's profile.
- groupsCount: System.Int32
  - The number of groups this user belongs to.
- applicationsCount: System.Int32
  - The number of applications assigned to this user.
- assignedRoleCount: System.Int32
  - The number of admin roles assigned directly to this user. Roles the user
holds through a group are not counted.
