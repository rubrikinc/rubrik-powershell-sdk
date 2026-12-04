### OktaConfigurationRule
OktaConfigurationRule is one rule of an Okta policy.

- principalId: System.String
  - ID of the principal of the rule.
- name: System.String
  - Name of the rule.
- nativeType: NativeType
  - Native type of the rule.
- priority: System.Int32
  - Position of the rule in the order Okta evaluates. The lowest is
evaluated first.
- status: IdentityStatus
  - Status of the rule.
- isSystem: System.Boolean
  - Determines whether Okta created the rule and it cannot be deleted.
- appliesTo: System.String
  - Who the rule applies to.
- network: System.String
  - Where the rule applies from. Empty when the rule has no network
condition.
- outcome: System.String
  - What the rule does, such as Allow or Deny.
- mfaRequired: System.Boolean
  - Determines whether the rule requires a second factor. Unset for a
rule type that has no such notion.
- lastUpdated: DateTime
  - Time the rule was last changed in Okta.
