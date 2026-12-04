### RscTag
Details of an RSC tag.

- id: System.String
  - ID of the RSC tag.
- name: System.String
  - Name of the RSC tag.
- description: System.String
  - Description of the RSC tag.
- lastModified: System.String
  - Time the RSC tag was last modified.
- slaDomainId: System.String
  - SLA Domain ID applied to the RSC tag.
- taggedObjects: list of TaggedObjects
  - Tagged objects of the RSC tag.
- taggedObjectCount: System.Int32
  - Total count of tagged objects.
- isArchived: System.Boolean
  - Specifies whether the tag is archived.
- key: System.String
  - Key of the RSC tag.
For single-value tags, this will be empty and only value is set.
- value: System.String
  - Value of the RSC tag.
For single-value tags, only this field is set.
- linkedNativeTags: list of LinkedNativeTags
  - Native tags from external source systems linked to this RSC tag.
One entry per native tag (flattened across sources). Empty when the
tag is not linked to any native tag source.
