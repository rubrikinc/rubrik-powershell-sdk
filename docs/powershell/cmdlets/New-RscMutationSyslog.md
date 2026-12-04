# New-RscMutationSyslog
## Subcommands
### addexportrule
Adds a syslog export rule on a Rubrik cluster (version 5.1 or later), naming the syslog server that receives its messages. Returns the new rule with its ID.

- There is a single argument of type AddSyslogExportRuleInput.
- Returns AddSyslogExportRuleReply.
### deleteexportrule
Deletes a syslog export rule from a Rubrik cluster (version 5.1 or later), by the rule ID from syslogExportRules.

- There is a single argument of type DeleteSyslogExportRuleInput.
- Returns System.String.
### testexportrule
Sends a test message from a Rubrik cluster (version 5.1 or later) to the syslog server described in the input, without saving a rule. Returns the message that was sent.

- There is a single argument of type TestSyslogExportRuleInput.
- Returns TestSyslogExportRuleReply.
### updateexportrule
Updates a syslog export rule on a Rubrik cluster (version 5.1 or later), by the rule ID from syslogExportRules, and returns the updated rule.

- There is a single argument of type UpdateSyslogExportRuleInput.
- Returns UpdateSyslogExportRuleReply.
