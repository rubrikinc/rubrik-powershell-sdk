### AgentCloudPolicyScope
Agents, tools and connections a policy applies to. A dimension left out
applies to every agent (tool, connection). The dimensions combine: all must
match. Tool scope applies to tool calls only.

- agents: AgentCloudAgentScopeTarget
  - Agents the policy applies to. IDs come from agentCloudAgents.
- tools: AgentCloudToolScopeTarget
  - Tools the policy applies to. IDs come from agentCloudTools.
- connections: AgentCloudConnectionScopeTarget
  - Connections the policy applies to: the policy acts only on traffic that
arrives through these connections. IDs come from airConnections.
