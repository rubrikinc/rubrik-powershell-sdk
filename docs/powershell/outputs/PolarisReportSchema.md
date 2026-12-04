### PolarisReportSchema
The schema of a polaris report.

- charts: list of ChartViewWithNames
  - All available charts of the report.
- chartSchema: ChartSchema
  - The chart schema that contains all available charts of the report.
- tables: list of TableViewWithNames
  - All available tables of the report.
- filters: list of PolarisReportFilters
  - All available filters of the report.
- config: PolarisReportSchemaConfig
  - Miscellaneous configurations for the report schema.
