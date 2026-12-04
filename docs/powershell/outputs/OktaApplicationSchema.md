### OktaApplicationSchema
The user profile schema of an application or an identity provider.

- id: System.String
  - The schema's ID, built from the ID of the application or identity
provider it belongs to.
- name: System.String
  - The schema's title.
- parentId: System.String
  - The ID of the application or identity provider the schema belongs to.
- parentType: OktaObjectType
  - Whether the schema belongs to an application or to an identity provider:
APPLICATION or IDENTITY_PROVIDER.
- attributeCount: System.Int32
  - The number of attributes in the schema.
- customAttributeCount: System.Int32
  - The number of custom attributes in the schema.
- profileMappingStatus: OktaProfileMappingStatus
  - Whether profile mappings were configured for the schema's parent at
backup time.
- parentName: System.String
  - The name of the application or identity provider the schema belongs to:
an application's label or an identity provider's name. Empty when the
snapshot does not hold the parent.
