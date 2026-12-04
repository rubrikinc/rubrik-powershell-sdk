### ReportFilter
A filter applied to a report, as returned in a report configuration.
+ Output projection of Filter. Separate from the Filter input so every field
+ projects 1:1: the backend populates it when assembling a
+ PolarisReportConfig reply, merging the deprecated values / values_v2 fields
+ into the single values list (see definition.GetFilterValues) and defaulting
+ an unspecified operator to IN.

- name: System.String
  - The name of the column or attribute this filter applies to.
- values: list of System.Strings
  - The values this filter matches on.
- operator: FilterOperator
  - The operator used for this filter. Defaults to FILTER_OPERATOR_UNSPECIFIED (IN behavior).
