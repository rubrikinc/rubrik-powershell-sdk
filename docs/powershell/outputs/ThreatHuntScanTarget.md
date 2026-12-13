### ThreatHuntScanTarget
A root object type a turbo hunt targets, as requested when it started.

- objectType: ThreatHuntRootObjectType
  - Root object type.
- objectIds: list of System.Strings
  - Object IDs of this type the caller can view, plus IDs that no longer
exist. Empty when is_all_objects is true.
- isAllObjects: System.Boolean
  - True when the hunt targeted all objects of this type. False for hunts
that have no persisted requested scan intent.
