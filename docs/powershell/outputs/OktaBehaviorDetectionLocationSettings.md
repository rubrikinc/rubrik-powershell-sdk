### OktaBehaviorDetectionLocationSettings
Settings of a location behavior detection.

- granularity: OktaBehaviorDetectionLocationGranularity
  - How precisely locations are compared.
- radiusKilometers: System.Single
  - The radius, in kilometers, within which locations count as the same. Set
only for the latitude-longitude granularity.
- numberOfAuthentications: System.Int32
  - The number of recent sign-ins used as the baseline for the evaluation.
