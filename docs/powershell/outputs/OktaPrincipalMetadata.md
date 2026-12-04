### OktaPrincipalMetadata
OktaPrincipalMetadata represents Okta-specific metadata of a policy or a
policy rule.

- policyType: System.String
  - Type Okta gives the policy or the rule, such as OKTA_SIGN_ON or
PASSWORD.
- priority: System.Int32
  - Position of the object in the order Okta evaluates. The lowest is
evaluated first.
- rulesCount: System.Int32
  - Number of rules the policy has.
- parentId: System.String
  - ID of the principal of the object this one belongs to.
- parentNativeType: NativeType
  - Native type of the object this one belongs to.
