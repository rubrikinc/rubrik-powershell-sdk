### ClusterNodeHardwareKind
Whether a node is a Rubrik appliance or third-party hardware, which tells
what its hardwareModel holds. A node reporting a Rubrik appliance node type
is a Rubrik appliance; a node reporting a product but no appliance node type
is third-party.

- RUBRIK_APPLIANCE - Rubrik appliance; hardwareModel is its Rubrik orderable part number, or
its product name when the model has no part number on record.
- THIRD_PARTY - Third-party hardware; hardwareModel is the vendor's product name.
