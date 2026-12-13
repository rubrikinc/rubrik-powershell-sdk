### OktaProfileMappingAttribute
A single attribute mapping: one target field and the expression that
populates it.

- targetField: System.String
  - The target field name that this attribute maps to.
- expression: System.String
  - Okta Expression Language mapping expression.
- pushStatus: OktaProfileMappingPushStatus
  - Push behavior for this attribute (push on create/update, or create only).
