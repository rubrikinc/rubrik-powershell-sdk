### AgentCloudNaturalLanguageRuleInput
The natural-language rule of a custom policy.

- instructions: System.String
  - What the policy checks for. At most 16,000 characters.
- definitions: System.String
  - Definitions of terms the instructions use. At most 16,000 characters.
- violates: System.String
  - What violates the policy. At most 16,000 characters.
- safe: System.String
  - What does not violate the policy. At most 16,000 characters.
- examples: list of AgentCloudNaturalLanguageExampleInputs
  - Examples of content and their expected classification. At most 20.
