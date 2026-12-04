### AirStructuredNLPolicy
Structured natural language policy which is created during generation, and then used as input for scoring.

- instructions: System.String
  - Instructions for the policy.
- definitions: System.String
  - Definitions for the policy.
- violates: System.String
  - What violates the policy.
- safe: System.String
  - What is considered safe.
- examples: list of AirNLPolicyExamples
  - Few-shot examples of inputs and their expected classification.
