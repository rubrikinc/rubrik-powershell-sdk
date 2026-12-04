### NgReportConfigInput
Configuration of an NG version report.

- name: System.String
  - Report name.
- reportViewType: PolarisReportViewType
  - Type of report.
- charts: list of ChartViewTypes
  - Selected report charts.
- chartConfigs: list of ReportChartConfigInputs
  - Selected chart configs in the report.
- table: TableViewType
  - The selected table of the report.
- filters: list of ReportFilterInputs
  - Filter selection for the report.
- sortBy: System.String
  - Column used to sort the table data in the report.
- sortOrder: SortOrder
  - Sort order used in the report.
