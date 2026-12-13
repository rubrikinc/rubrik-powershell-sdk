### OktaWorkflowType
Workflow type as reported by the Okta Workflows source.

- OKTA_WORKFLOW_TYPE_UNSPECIFIED - Unspecified workflow type.
- OKTA_WORKFLOW_TYPE_SCHEDULED - Scheduled workflow -- runs on a time-based trigger.
- OKTA_WORKFLOW_TYPE_HELPER - Helper flow -- invoked by another workflow rather than triggered directly.
- OKTA_WORKFLOW_TYPE_DELEGATED - Delegated flow -- run on behalf of another flow.
- OKTA_WORKFLOW_TYPE_API - API-triggered workflow -- invoked via the Okta Workflows API.
- OKTA_WORKFLOW_TYPE_APP_EVENT - App-event workflow -- triggered by an Okta application event (e.g. a user
added to a group).
- OKTA_WORKFLOW_TYPE_REVOKE - Revoke flow -- runs when a connector's OAuth token is revoked.
- OKTA_WORKFLOW_TYPE_AUTHPING - Authping flow -- used by a connector to verify its credentials are still
valid.
- OKTA_WORKFLOW_TYPE_ACTION - Action flow -- implements a custom connector action.
- OKTA_WORKFLOW_TYPE_REGISTER - Register flow -- called when a webhook connector is activated.
- OKTA_WORKFLOW_TYPE_DEREGISTER - Deregister flow -- called when a webhook connector is deactivated.
- OKTA_WORKFLOW_TYPE_WEBHOOK - Webhook flow -- triggered by an inbound webhook event.
- OKTA_WORKFLOW_TYPE_POLLING_MONITOR - Polling monitor flow -- triggered on a polling schedule to watch for
external changes.
