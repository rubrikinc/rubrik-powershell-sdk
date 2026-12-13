### OktaApplication
Okta Application information.

- id: System.String
  - The application's ID.
- label: System.String
  - The application's label.
- status: OktaApplicationStatus
  - The application's status.
- signOnMode: OktaApplicationSignOnMode
  - The application's sign-on mode.
- usersCount: System.Int32
  - The number of users assigned to this application.
- groupsCount: System.Int32
  - The number of groups assigned to this application.
- policiesCount: System.Int32
  - The number of policies associated with this application.
- groupPushMappingsCount: System.Int32
  - The number of group push mappings for this application.
- provisioningStatus: OktaProvisioningStatus
  - Provisioning connection status derived at browse time.
- profileMappingStatus: OktaProfileMappingStatus
  - Whether profile mappings were configured for this app at backup time.
- assignedRoleCount: System.Int32
  - The number of admin roles assigned to this application.
- applicationSchema: OktaApplicationSchema
  - The application's user profile schema in the snapshot. Null when the
snapshot holds no schema for the application. Only the applications list
fills it.
