# New-RscMutationAccount
## Subcommands
### createorg
Creates a new tenant organization in the account.

- There is a single argument of type CreateOrgInput.
- Returns CreateOrgReply.
### createorgswitchsession
Creates a session token for the calling user in another organization they belong to, so they can switch
to it.

- There is a single argument of type CreateOrgSwitchSessionInput.
- Returns CreateOrgSwitchSessionReply.
### createrole
Deprecated; use mutateRole. Creates a custom role with the given name, description, and permissions and returns its ID.

- There are 4 arguments.
    - name - System.String
    - description - System.String
    - isSynced - System.Boolean: Determines whether the role is marked to be synced to Rubrik CDM; false if null.
    - permissions - list of PermissionInputs: Permissions in the role.
- Returns System.String.
### createuser
Create a new user.

- There are 2 arguments.
    - email - System.String: User email.
    - roleIds - list of System.Strings: Role IDs to assign to the user.
- Returns System.String.
### createuserwithpassword
Creates a new user with a set password.

- There is a single argument of type CreateUserWithPasswordInput.
- Returns System.String.
### deleteorg
Deletes the given tenant organization and returns true on success.

- There is a single argument of type DeleteOrgInput.
- Returns System.Boolean.
### deleterole
Deletes a role.

- There is a single argument of type System.String.
- Returns System.Boolean.
### deletessogroups
Removes the given single sign-on (SSO) groups from the account.

- There is a single argument of type DeleteSsoGroupsFromAccountInput.
- Returns System.Boolean.
### deletetotpconfig
Reset TOTP configuration for a user. Return true when the operation succeeds.

- There is a single argument of type System.String.
- Returns System.Boolean.
### deletetotpconfigs
Reset TOTP configuration for multiple users. Return true when the operation succeeds.

- There is a single argument of type DeleteTotpConfigsInput.
- Returns System.Boolean.
### deleteusers
Deletes the given users from the account.

- There is a single argument of type list of System.Strings.
- Returns System.Boolean.
### generatetotpsecret
Generate TOTP secret for a user.

- There is a single argument of type System.String.
- Returns GenerateTotpSecretReply.
### mutaterole
If roleId is not provided, a new role is created. If roleId is provided, the role's
permissions are updated by the list in the request: permissions not included are removed.
To change a role, first retrieve its current permissions, modify them, and send the complete list.

A role is either object-scoped (permissions) or tag-scoped (tagPermissions), never both.

The permissions that can be assigned to custom roles can change over time. Permissions that
are deprecated, or reserved for Rubrik's internal use, can't be assigned to custom roles.

- There are 7 arguments.
    - roleId - System.String: ID of the role.
    - name - System.String: Name of the role.
    - description - System.String: Description of the role.
    - permissions - list of PermissionInputs: Object-scoped permissions in the role. A role is either object-scoped (permissions) or tag-scoped (tagPermissions), never both.
    - protectableClusters - list of System.Strings: List of protectable clusters.
    - isSynced - System.Boolean: Determines whether the role is marked to be synced to Rubrik CDM; false if null.
    - tagPermissions - list of TagPermissionInputs: Tag-scoped permissions in the role. A role is either object-scoped (permissions) or tag-scoped (tagPermissions), never both.
- Returns System.String.
### updateorg
Updates the settings of an existing tenant organization.

- There is a single argument of type UpdateOrgInput.
- Returns UpdateOrgReply.
### updaterole
Deprecated; use mutateRole. Replaces a custom role's name, description, and permissions.

- There are 5 arguments.
    - roleId - System.String: ID of the role.
    - name - System.String
    - description - System.String
    - isSynced - System.Boolean: Determines whether the role is marked to be synced to Rubrik CDM; false if null.
    - permissions - list of PermissionInputs: Permissions in the role.
- Returns System.Boolean.
