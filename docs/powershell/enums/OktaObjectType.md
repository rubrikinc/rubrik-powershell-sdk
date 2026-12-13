### OktaObjectType
The type of an Okta object or sub-object.

Two surfaces share this enum: the dependency-graph API, which only ever names
top-level objects a user can select, and the snapshot diff, which also
addresses the sub-objects contained inside them. Adding coverage for a new
Okta type means adding a value here; never renumber an existing one.

A value no public API takes or returns is tagged IN_DEVELOPMENT, which keeps
it in the internal GraphQL schema only. Tag a new value the same way until a
public API uses it.

- UNSPECIFIED - Unspecified type.
- USER - User object.
- GROUP - Group object.
- APPLICATION - Application object.
- POLICY - Policy object.
- NETWORK_ZONE - Network zone object.
- AUTH_SERVER - Authorization server object.
- IDENTITY_PROVIDER - Identity provider object.
- GROUP_RULE - Group rule object.
- WORKFLOW - Okta Workflows flow object.
- WORKFLOW_DATA_TABLE - Okta Workflows data table object.
- EVENT_HOOK - Event hook object.
- INLINE_HOOK - Inline hook object.
- USERS_OF_GROUP - Represents all users belonging to a group, treated as a single selectable
unit.
- POLICY_RULE - A rule inside a policy.
- AUTH_SERVER_SCOPE - A scope defined on an authorization server.
- AUTH_SERVER_CLAIM - A claim defined on an authorization server.
- AUTH_SERVER_POLICY - A policy inside an authorization server.
- AUTH_SERVER_POLICY_RULE - A rule inside an authorization-server policy. It sits two levels below the
authorization server, which is the review unit a diff groups it under.
- GROUP_PUSH_MAPPING - A group push mapping. Okta gives it its own id and lifecycle, so it is an
object rather than a relationship on the application that contains it.
- PROVISIONING_SETTING - An application's provisioning setting, keyed by feature name rather than by
a name of its own.
- USER_TYPE - A user type.
- USER_SCHEMA - The profile schema belonging to a user type.
- PROFILE_MAPPING - A profile mapping between two endpoints. It has no name of its own; its
endpoint pair identifies it.
- IDP_KEY_CREDENTIAL - A key credential belonging to an identity provider, identified by its kid.
- AUTHENTICATOR - An authenticator.
- ADMIN_ROLE_ASSIGNMENT - An admin role assigned to a user or a group.
- ADMIN_ROLE - A standard or custom admin role.
- RESOURCE_SET - A custom resource set.
- APPLICATION_CLAIM - A federated claim configured on an application, injected into the OIDC
tokens or SAML assertions issued for that app.
- BEHAVIOR_DETECTION - A behavior detection rule.
- GENERAL_SECURITY_SETTING - An org-wide general security setting, such as ThreatInsight.
- DEVICE_ASSURANCE_POLICY - A device assurance policy.
- GROUP_SCHEMA - The org's group profile schema.
- APPLICATION_SCHEMA - The user profile schema of an application or an identity provider.
- APPLICATION_GRANT - An admin scope consent grant on an application, which lets an OAuth app
call the Okta management API for the granted scope.
