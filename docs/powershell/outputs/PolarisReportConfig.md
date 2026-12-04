### PolarisReportConfig
The saved configurations of a report.

- id: System.Int64
  - Report ID.
- name: System.String
  - Report name.
- reportViewType: PolarisReportViewType
  - Type of report.
- charts: list of ChartViewTypes
  - A list of selected charts in the report.
- table: TableViewType
  - The selected table in the report.
- sortBy: System.String
  - The selected order of sorting in the report.
- fid: System.String
  - Report forever ID.
- reportRoom: ReportRoomType
  - Room of report.
- displayableColumns: list of System.Strings
  - The default displayable columns of the report table.
- formatConfig: ReportFormat
  - The default data size format of the report table.
- chartConfigs: list of ReportChartConfigV2s
  - A list of selected chart configs in the report.
- filters: list of ReportFilters
  - The filters that select which rows appear in the report.
- sortOrder: SortOrder
  - The selected sortOrder in the report.
