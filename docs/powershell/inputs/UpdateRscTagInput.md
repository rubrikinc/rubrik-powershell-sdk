### UpdateRscTagInput
Request to update an RSC tag.

- id: System.String
  - ID of the RSC tag to update.
- name: System.String
  - Name of the RSC tag to update.
Deprecated. Use value instead.
- description: System.String
  - Description of the RSC tag to update.
- key: System.String
  - Key of the RSC tag to update.
For single-value tags, leave this field empty and only set value.
- value: System.String
  - Value of the RSC tag to update.
For single-value tags, only set this field. It replaces the old name field.
