### AgentCloudToolFilter
Filter for tools. Set fields combine: a tool must match each.

- ids: list of System.Strings
  - Tool IDs.
- nameSearch: System.String
  - Case-insensitive substring of the tool name.
- names: list of System.Strings
  - Exact tool names, ignoring case.
- statuses: list of AgentCloudAuthorizationStatuss
  - Authorization statuses.
