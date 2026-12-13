### OktaUsersOfGroup
Represents a group's set of users as one selectable unit.

- id: System.String
  - Unique identifier for this users-of-group object.
- groupId: System.String
  - ID of the group whose users this object represents.
- name: System.String
  - Display name for this users-of-group object.
- hasStagedUser: System.Boolean
  - True when at least one of the group's members is currently STAGED.
- hasLockedOutUser: System.Boolean
  - True when at least one of the group's members is currently LOCKED_OUT.
