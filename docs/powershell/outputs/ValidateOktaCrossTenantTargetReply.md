### ValidateOktaCrossTenantTargetReply
Reply message reporting the entity types present in the source snapshot that
the destination Okta tenant cannot accept because it lacks the required Okta
license. Both lists empty means the destination is fully compatible.

- unsupportedObjectTypes: list of OktaObjectTypes
  - Whole-entity types the destination tenant is not licensed for.
- unsupportedPolicyTypes: list of OktaPolicyTypes
  - Policy sub-types the destination tenant is not licensed for. Policies are
licensed by sub-type, so incompatible policies are reported here rather than
with the unsupported object types.
