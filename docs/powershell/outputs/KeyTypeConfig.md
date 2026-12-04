### KeyTypeConfig
Configuration for a key type option.

- value: System.String
  - Key type value, e.g. "rsa" or "ec".
- label: System.String
  - Human-readable name for this key type option, e.g. "RSA" or "ECC".
- isDefault: System.Boolean
  - Whether this is the default key type.
- keyStrengths: list of KeyStrengthConfigs
  - Supported key strengths for this key type.
