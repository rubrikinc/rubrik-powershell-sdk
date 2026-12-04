### Activity
An activity that occurred on RSC or a Rubrik cluster.

- id: System.String
  - The ID of the activity.
- time: DateTime
  - The time at which this activity occurred.
- type: ActivityTypeEnum
  - The type of this activity.
- status: ActivityStatusEnum
  - The status of this activity.
- severity: ActivitySeverityEnum
  - The severity of this activity.
- message: System.String
  - The message attached to this activity.
- objectId: System.String
  - The ID of the object associated with this activity.
- objectType: ActivityObjectTypeEnum
  - The type of the object associated with this activity.
- clusterId: System.String
  - The ID of the Rubrik cluster where this activity occurred.
- progress: System.String
  - The current progress of this activity.
- activityInfo: System.String
  - Additional information pertaining to this activity.
- errorInfo: System.String
  - Information about the Rubrik error associated with this activity.
- templateName: System.String
  - The name of the template that generated this activity. Empty for older
activities that were stored without a template name.
- activitySeries: ActivitySeries
  - The activity series to which this activity belongs.
