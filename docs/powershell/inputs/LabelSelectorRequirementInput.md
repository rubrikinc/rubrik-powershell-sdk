### LabelSelectorRequirementInput
Supported in v9.6+
v9.6: A label selector requirement for matching workloads by key, operator, and values.
v9.7: A label selector requirement on a namespace label.

- key: System.String
  - Required. Supported in v9.6+
The label key.
- values: list of System.Strings
  - List of string values for the label selector requirement. The operator is applied against these values.
- operator: System.String
  - Required. Supported in v9.6+
The operator. One of: In, NotIn, Exists, DoesNotExist.
