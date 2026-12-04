### GpoLabelPaths
GpoLabelPaths names one policy insight surfaced by a GPO change.

Deprecated in practice: use PolicyInsightDetails via policy_insight_details instead.

- label: GpoChangeLabel
  - The applicable GPO change label.
- paths: list of DiffPaths
  - One DiffPath per changed leaf belonging to this insight.
- policyInsights: PolicyInsight
  - The applicable policy insight.
