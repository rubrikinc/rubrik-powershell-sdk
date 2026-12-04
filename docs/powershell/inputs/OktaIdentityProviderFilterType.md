### OktaIdentityProviderFilterType
The type of filter to apply to identity providers.

- searchFilter: OktaSearchFilter
  - Free-text search by IdP name. Maps to the "Search by policy
name" input in the UI.
- policyRuleIdFilter: OktaIdentityProviderPolicyRuleIdFilter
  - Filter by policy rule ID -- returns IdPs that are included in
the specified IdP Discovery routing rules via IdpsInclude.
- authenticatorIdFilter: OktaIdentityProviderAuthenticatorIdFilter
  - Filter by authenticator ID.
