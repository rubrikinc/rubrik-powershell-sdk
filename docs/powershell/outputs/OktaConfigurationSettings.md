### OktaConfigurationSettings
GetOktaConfigurationSettingsReply contains the settings of an Okta policy
or policy rule.

- nativeType: NativeType
  - Native type of the object.
- policyType: System.String
  - Type Okta gives the policy or the rule, such as OKTA_SIGN_ON or
PASSWORD.
- priority: System.Int32
  - Position of the object in the order Okta evaluates. The lowest is
evaluated first.
- isSystem: System.Boolean
  - Determines whether Okta created the object and it cannot be deleted.
- status: IdentityStatus
  - Status of the object.
- lastUpdated: DateTime
  - Time the object was last changed in Okta.
- description: System.String
  - Description of the object.
- parent: OktaConfigurationRef
  - Object this one belongs to. Unset for an Okta policy.
- root: OktaConfigurationRef
  - Topmost object this one sits under. Unset when it is the parent or
there is none.
- uniformJson: System.String
  - Settings as a JSON tree of nodes with friendly_name, display_value and
children.
- rawJson: System.String
  - Settings as the JSON documents Okta returns, keyed by conditions,
actions and settings.
