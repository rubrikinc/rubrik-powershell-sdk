### AirBlockMessageDisclosure
How much policy detail an in-session block or ask message discloses.

- BLOCK_MESSAGE_DISCLOSURE_UNSPECIFIED - The policy inherits the account-level default message. When no default
is set, the served message is reference ID only.
- BLOCK_MESSAGE_DISCLOSURE_REF_ID_ONLY - Only the reference ID is shown.
- BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME - The policy name is shown.
- BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME_AND_REASONING - The policy name and reasoning are shown. Falls back to the policy name
alone when no reasoning is available.
