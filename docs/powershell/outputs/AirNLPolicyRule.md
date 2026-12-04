### AirNLPolicyRule
Policy rule that defines a structured natural language policy to be used
for evaluation by an LLM as a Judge to determine if a policy is violated.

- version: System.Int32
  - Rule version.
- structuredPrompt: AirStructuredNLPolicy
  - Structured natural language prompt to be used for evaluation.
- minConfidence: System.Single
  - Minimum confidence value required from the LLM (0.0-1.0).
