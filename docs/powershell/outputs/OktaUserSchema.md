### OktaUserSchema
A user profile schema. Each user type has one.

- id: System.String
  - The ID of the user type the schema belongs to. Recovery takes this ID in
RecoverOktaTenantInput.user_type_ids.
- name: System.String
  - The schema's title.
- attributeCount: System.Int32
  - The number of attributes in the schema.
- customAttributeCount: System.Int32
  - The number of custom attributes in the schema.
