### PolicyInsightDetails
PolicyInsightDetails groups, for one policy insight, the diff-tree paths whose
changed leaves belong to that insight.

- policyInsight: PolicyInsight
  - The applicable policy insight.
- paths: list of DiffPaths
  - One DiffPath per changed leaf belonging to this insight. Populated only
when returnDiffJson is true; empty otherwise.
