# New-RscMutationWebhook
## Subcommands
### createv2
Creates a webhook that sends events, audits, or identity activity matching its subscription to an external HTTPS endpoint. It starts ENABLED, and the reply returns its ID.

- There is a single argument of type CreateWebhookV2Input.
- Returns CreateWebhookV2Reply.
### deletev2
Delete webhook configuration.

- There is a single argument of type DeleteWebhookV2Input.
- Returns System.String.
### generatepreviewmessagefortemplate
Renders the supplied template text against sample data and returns the result, so a custom template can be checked before it is saved. Nothing is sent or stored, and rendering errors come back in errorInfo.

- There is a single argument of type GeneratePreviewMessageForWebhookTemplateInput.
- Returns GeneratePreviewMessageForWebhookTemplateReply.
### sendtestmessageto
Sends a sample message using connection settings in the request, without saving a webhook, to check them before createWebhookV2; use sendTestMessageToExistingWebhook for a saved webhook. Failures come back in errorInfo with isSuccessful false.

- There is a single argument of type SendTestMessageToWebhookInput.
- Returns SendTestMessageToWebhookReply.
### sendtestmessagetoexisting
Sends a sample message to a saved webhook using its stored URL, authentication, and template; a successful test re-enables an AUTO_DISABLED webhook. Failures come back in errorInfo with isSuccessful false.

- There is a single argument of type SendTestMessageToExistingWebhookInput.
- Returns SendTestMessageToExistingWebhookReply.
### testexisting
Test an existing webhook.

- There is a single argument of type TestExistingWebhookInput.
- Returns TestExistingWebhookReply.
### update
Update a webhook.

- There is a single argument of type UpdateWebhookInput.
- Returns UpdateWebhookReply.
### updatestatus
Enables or disables a webhook; AUTO_DISABLED is set only by the system and is rejected. Failures, including a provider type not available to the account, come back in errorInfo. A disabled webhook keeps delivering messages for one minute after it is disabled, so a webhook disabled because its endpoint is wrong or compromised still receives up to one minute of data; delete the webhook to stop delivery immediately. Disabling an already disabled webhook keeps the original one-minute deadline.

- There is a single argument of type UpdateWebhookStatusInput.
- Returns UpdateWebhookStatusReply.
### updatev2
Replaces a webhook's configuration with the full settings supplied, not only the changed fields; use updateWebhookStatus to change its status. Stored authentication changes only when updateAuthInfo is true, and the call fails if nothing changed.

- There is a single argument of type UpdateWebhookV2Input.
- Returns UpdateWebhookV2Reply.
