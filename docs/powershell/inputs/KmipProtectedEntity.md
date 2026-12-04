### KmipProtectedEntity
A reference to an entity protected by a KMIP server. Today every entity is a
cluster -- CDM or RSC-P -- and entity_id is its UUID. The name is deliberately
broader than "cluster" because the column it maps to
(kmip_assignments.entity_id) is not restricted to clusters.

- entityId: System.String
  - The ID of the entity. For a cluster, this is its UUID.
- entityType: KmipProtectedEntityType
  - The type of the entity.
