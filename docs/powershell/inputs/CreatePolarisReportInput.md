### CreatePolarisReportInput
Parameters for creating a report with configurations.

- name: System.String
  - Report name.
- reportViewType: PolarisReportViewType
  - Type of report.
- room: ReportRoomType
  - Room of report.
- charts: list of ChartViewTypes
  - Selected charts of the report.
- chartConfigs: list of ReportChartConfigInputs
  - The selected chart configs in the report.
- table: TableViewType
  - The selected table of the report.
- filters: list of ReportFilterInputs
  - The filters that select which rows appear in the report.
- sortBy: System.String
  - The selected order of sorting in the report.
- sortOrder: SortOrder
  - The selected sortOrder in the report.
- formatConfig: FormatInput
  - The selected format options for fields in the report.
