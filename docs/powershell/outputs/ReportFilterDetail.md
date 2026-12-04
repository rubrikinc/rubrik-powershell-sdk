### ReportFilterDetail
FilterDetail contains all the possible configuration for a filter for a
certain dataViewType.

- name: System.String
  - The unique name and identifier of the filter.
- displayName: System.String
  - The human-readable display name of the filter.
- dataType: DataTypeEnum
  - The data type of the filter's values.
- type: FilterTypeEnum
  - The filter type; the preferred way for the UI to populate the values to
filter with.
- values: list of DisplayableValues
  - The possible values of the filter.
- defaultValues: list of DisplayableValues
  - The default values selected for the filter.
