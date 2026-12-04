### OktaBehaviorDetection
Behavior detection information.

- id: System.String
  - The behavior detection's ID. When the behavior is missing from the
snapshot, this holds the behavior's name instead.
- name: System.String
  - The behavior detection's display name.
- isMissingFromSnapshot: System.Boolean
  - Whether the behavior is referenced by name in a policy rule but does not
exist in the snapshot. Such a behavior cannot be recovered.
- type: OktaBehaviorDetectionType
  - The behavior detection's type. Unspecified when the behavior is missing
from the snapshot.
- status: OktaBehaviorDetectionStatus
  - The behavior detection's status. Unspecified when the behavior is missing
from the snapshot.
- policiesCount: System.Int32
  - The number of policies that reference this behavior detection. Unset when
the behavior is missing from the snapshot.
- settings: OktaBehaviorDetectionSettingsUnion
  - The type-specific settings of the behavior detection.
