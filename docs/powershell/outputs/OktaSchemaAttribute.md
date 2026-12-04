### OktaSchemaAttribute
An attribute of a user, group, application or identity provider schema.

- id: System.String
  - The attribute's ID, which is its variable name. It is unique within a
schema.
- label: System.String
  - The attribute's label.
- variableName: System.String
  - The attribute's variable name.
- attributeType: OktaSchemaAttributeType
  - Whether Okta defines the attribute or the org added it.
- dataType: System.String
  - The attribute's data type as Okta stores it, such as string or boolean.
- profileSourceConfiguration: OktaSchemaAttributeProfileSourceConfiguration
  - Where the attribute takes its value from. Set for user and group schema
attributes only.
- profileSources: list of OktaSchemaAttributeProfileSources
  - The attribute's profile sources, highest priority first. Set for user and
group schema attributes only.
