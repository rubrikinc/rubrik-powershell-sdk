### AgentCloudAgentFilter
Filter for agents. Set fields combine: an agent must match each.

- ids: list of System.Strings
  - Agent IDs.
- nameSearch: System.String
  - Case-insensitive substring of the agent name.
- names: list of System.Strings
  - Exact agent names, ignoring case.
- statuses: list of AgentCloudAuthorizationStatuss
  - Authorization statuses.
