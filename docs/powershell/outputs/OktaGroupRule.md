### OktaGroupRule
Group rule information.

- id: System.String
  - The group rule's ID.
- name: System.String
  - The group rule's name.
- status: OktaGroupRuleStatus
  - The group rule's status.
- condition: System.String
  - The group rule's condition (OEL expression value).
- assignedGroupsCount: System.Int32
  - The number of groups assigned (targeted) by this group rule.
- excludedUsersCount: System.Int32
  - The number of users excluded by this group rule.
