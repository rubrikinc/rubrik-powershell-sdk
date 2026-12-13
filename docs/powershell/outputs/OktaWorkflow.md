### OktaWorkflow
Represents an Okta Workflows flow ("Flow"). The selectable /
recoverable unit and the member of OktaUnifiedObjectUnion.

- id: System.String
  - Unique object ID of the workflow (UUID).
- name: System.String
  - Display name.
- status: OktaWorkflowStatus
  - Lifecycle status.
- connectionCount: System.Int32
  - Number of connections this workflow uses.
- dataTableCount: System.Int32
  - Number of data tables this workflow uses.
- helperFlowCount: System.Int32
  - Number of helper flows this workflow invokes.
- type: OktaWorkflowType
  - Workflow type as reported by the source.
- folderPath: System.String
  - Folder path of the workflow within the Okta Workflows folder tree: the
ancestor folder names joined by "/", with no leading slash
(e.g. "HR/onboarding"). A workflow directly under a root folder gets that
folder's name.
- callerFlowCount: System.Int32
  - Number of caller flows that invoke this workflow as a helper.
