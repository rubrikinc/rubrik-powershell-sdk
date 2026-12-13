### OktaGroupIdentityProviderFilter
Filter for narrowing OktaGroups to the groups assigned to one or more
IdPs via `policy.provisioning.groups.assignments`. The result is the
union of provisioning-assignment groups across all specified IdPs.

- values: list of System.Strings
  - Identity provider IDs whose `policy.provisioning.groups.assignments`
to return as groups.
