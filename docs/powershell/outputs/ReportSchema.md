### ReportSchema
The schema of a report: its columns, filters, default sort, and available
charts.

- allColumns: list of Columns
  - The complete set of columns available for the report.
- tableColumns: list of Columns
  - The columns shown in the report's table view.
- filters: list of ReportFilterDetails
  - The filters available for the report.
- sortBy: Column
  - The column the report is sorted by, by default.
- sortOrder: SortOrder
  - The default sort order of the report.
- chartConfigs: list of ChartConfigs
  - The chart configurations available for the report.
