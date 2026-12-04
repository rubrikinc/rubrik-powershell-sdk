### CreateRscTagInput
Request to create an RSC tag.

- name: System.String
  - Name of the RSC tag to create.
Deprecated. Use value instead.
- description: System.String
  - Description of the RSC tag to create.
- tagRules: list of TagRules
  - A collection of rules that the tag utilizes to label objects.
- key: System.String
  - Key of the RSC tag to create.
For single-value tags, leave this field empty and only set value.
- value: System.String
  - Value of the RSC tag to create.
For single-value tags, only set this field. It replaces the old name field.
