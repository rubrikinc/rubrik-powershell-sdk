### OktaNetworkZoneFilterType
The type of filter to apply to network zones.

- searchFilter: OktaSearchFilter
  - Filter by network zone name (substring match).
- policyRuleIdFilter: OktaNetworkZonePolicyRuleIdFilter
  - Filter by policy rule ID. No-op until relationship impl is complete.
- idFilter: OktaNetworkZoneIdFilter
  - Filter by specific network zone IDs.
- threatInsightFilter: OktaNetworkZoneThreatInsightFilter
  - Filter to the zones on ThreatInsight's exclude list.
