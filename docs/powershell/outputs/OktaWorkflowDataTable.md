### OktaWorkflowDataTable
Represents an Okta Workflows data table ("Table" in product
terminology).

- id: System.String
  - Unique object ID of the data table (UUID).
- name: System.String
  - Display name.
- rowCount: System.Int32
  - Total row count in the data table.
- createdOn: DateTime
  - Timestamp the data table was created in the source tenant.
- associatedWorkflowCount: System.Int32
  - Number of workflows associated with this data table.
