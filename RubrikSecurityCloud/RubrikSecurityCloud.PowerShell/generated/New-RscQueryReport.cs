// New-RscQueryReport.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Management.Automation;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using GraphQL;
using RubrikSecurityCloud;
using RubrikSecurityCloud.Types;
using RubrikSecurityCloud.NetSDK.Client;
using RubrikSecurityCloud.PowerShell.Private;

// ignore warning 'Missing XML comment'
#pragma warning disable 1591

namespace RubrikSecurityCloud.PowerShell.Cmdlets
{
    /// <summary>
    /// Create a new RscQuery object for any of the 29
    /// operations in the 'Report' API domain:
    /// ChartData, Chema, CloudDirectEventSeriesTask, CloudDirectJobRecentErrors, ClusterMigrationCount, ClusterMigrationJobStatus, ClusterMigrationStatus, Custom, CustomReports, Data, DatabaseLogForCluster, DatabaseLogingPropertiesForCluster, GenerateCloudDirectTask, GenerateNasMigration, HealthCheckError, Objects, PolarisConfig, PolarisTableIntrospection, Polarischema, Recovery, RscConfigs, ScheduledReport, ScheduledReports, SkippedTeamsSite, Sonar, SonarContent, SonarRow, TableData, or TemplatesByCategories.
    /// </summary>
    /// <description>
    /// New-RscQueryReport creates a new
    /// query object for operations
    /// in the 'Report' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 29 operations
    /// in the 'Report' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: ChartData, Chema, CloudDirectEventSeriesTask, CloudDirectJobRecentErrors, ClusterMigrationCount, ClusterMigrationJobStatus, ClusterMigrationStatus, Custom, CustomReports, Data, DatabaseLogForCluster, DatabaseLogingPropertiesForCluster, GenerateCloudDirectTask, GenerateNasMigration, HealthCheckError, Objects, PolarisConfig, PolarisTableIntrospection, Polarischema, Recovery, RscConfigs, ScheduledReport, ScheduledReports, SkippedTeamsSite, Sonar, SonarContent, SonarRow, TableData, or TemplatesByCategories.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryReport -ChartData).Info().
    /// Each operation also has its own set of fields that can be
    /// selected for retrieval. If you do not specify any fields,
    /// a set of default fields will be selected. The selection is
    /// rule-based, and tries to select the most commonly used fields.
    /// For example if a field is named 'id' or 'name', 
    /// it will be selected. If you give -FieldProfile DETAIL, then
    /// another set of rules will be used to select more fields on top
    /// of the default fields. The set of rules for selecting fields
    /// is called a field profile. You can specify a field profile
    /// with the -FieldProfile parameter. You can add or remove fields
    /// from the field profile with the -AddField and -RemoveField
    /// parameters. If you end up with too many -AddField and -RemoveField
    /// parameters, you can list them in a text file, one per line,
    /// with a '+' or '-' prefix, and pass the file name to the
    /// -FilePatch parameter. Profiles and Patches are one way to
    /// customize the fields that are selected. Another way is to
    /// specify the fields by passing the -Field parameter an object
    /// that contains the fields you want to select as properties.
    /// Any property that is not null in that object is interpreted
    /// as a field to select
    /// (and the actual values they are set to do not matter).
    /// The [RubrikSecurityCloud.Types] namespace
    /// contains a set of classes that you can use to specify fields.
    /// To know what [RubrikSecurityCloud.Types] object to use
    /// for a specific operation,
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryReport -ChartData).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the ChartData operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ChartData
    /// 
    /// $query = New-RscQueryReport -Operation ChartData
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.chartView = $someChartViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ChartViewType]) for enum values.
    /// # OPTIONAL
    /// $query.Var.chartConfig = @{
    /// 	# REQUIRED
    /// 	reportType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
    /// 	# REQUIRED
    /// 	attributes = @(
    /// 		$someReportAttribute # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportAttribute]) for enum values.
    /// 	)
    /// 	# REQUIRED
    /// 	measures = @(
    /// 		$someReportMeasure # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportMeasure]) for enum values.
    /// 	)
    /// 	# REQUIRED
    /// 	chartType = $someChartType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ChartType]) for enum values.
    /// 	# OPTIONAL
    /// 	gridPosition = @{
    /// 		# REQUIRED
    /// 		x = $someInt
    /// 		# REQUIRED
    /// 		y = $someInt
    /// 		# REQUIRED
    /// 		w = $someInt
    /// 		# REQUIRED
    /// 		h = $someInt
    /// 	}
    /// 	# OPTIONAL
    /// 	sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// }
    /// # REQUIRED
    /// $query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filters = @(
    /// 	@{
    /// 		# REQUIRED
    /// 		name = $someString
    /// 		# OPTIONAL
    /// 		values = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.timezone = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ChartDataResult
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Chema operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Chema
    /// 
    /// $query = New-RscQueryReport -Operation Chema
    /// 
    /// # REQUIRED
    /// $query.Var.dataView = $someDataViewTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataViewTypeEnum]) for enum values.
    /// # OPTIONAL
    /// $query.Var.timezone = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ReportSchema
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudDirectEventSeriesTask operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: CloudDirectEventSeriesTask
    /// 
    /// $query = New-RscQueryReport -Operation CloudDirectEventSeriesTask
    /// 
    /// # REQUIRED
    /// $query.Var.eventSeriesId = $someString
    /// # REQUIRED
    /// $query.Var.clusterId = $someString
    /// # REQUIRED
    /// $query.Var.objectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CloudDirectEventSeriesTaskReportReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudDirectJobRecentErrors operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: CloudDirectJobRecentErrors
    /// 
    /// $query = New-RscQueryReport -Operation CloudDirectJobRecentErrors
    /// 
    /// # REQUIRED
    /// $query.Var.eventSeriesId = $someString
    /// # REQUIRED
    /// $query.Var.clusterId = $someString
    /// # REQUIRED
    /// $query.Var.objectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CloudDirectJobRecentErrorsReportReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterMigrationCount operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ClusterMigrationCount
    /// 
    /// $query = New-RscQueryReport -Operation ClusterMigrationCount
    /// 
    /// # OPTIONAL
    /// $query.Var.status = @(
    /// 	$someCdmReportMigrationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmReportMigrationStatus]) for enum values.
    /// )
    /// # OPTIONAL
    /// $query.Var.clusterUuid = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ReportsMigrationCount
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterMigrationJobStatus operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ClusterMigrationJobStatus
    /// 
    /// $query = New-RscQueryReport -Operation ClusterMigrationJobStatus
    /// 
    /// # OPTIONAL
    /// $query.Var.clusterUuid = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ClusterReportMigrationJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterMigrationStatus operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ClusterMigrationStatus
    /// 
    /// $query = New-RscQueryReport -Operation ClusterMigrationStatus
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.clusterUuid = $someString
    /// # REQUIRED
    /// $query.Var.status = @(
    /// 	$someCdmReportMigrationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmReportMigrationStatus]) for enum values.
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ReportMigrationStatusConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Custom operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Custom
    /// 
    /// $query = New-RscQueryReport -Operation Custom
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.filter = @{
    /// 	# OPTIONAL
    /// 	searchTerm = $someString
    /// 	# OPTIONAL
    /// 	reportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
    /// 	# OPTIONAL
    /// 	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
    /// 	# OPTIONAL
    /// 	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// 	# OPTIONAL
    /// 	createdBy = $someString
    /// }
    /// # OPTIONAL
    /// $query.Var.sortBy = $someCustomReportSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CustomReportSortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CustomReportInfoConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CustomReports operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: CustomReports
    /// 
    /// $query = New-RscQueryReport -Operation CustomReports
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	searchTerm = $someString
    /// 	# OPTIONAL
    /// 	reportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
    /// 	# OPTIONAL
    /// 	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
    /// 	# OPTIONAL
    /// 	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// 	# OPTIONAL
    /// 	createdBy = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;CustomReportInfo&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Data operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Data
    /// 
    /// $query = New-RscQueryReport -Operation Data
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.dataView = $someDataViewTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataViewTypeEnum]) for enum values.
    /// # REQUIRED
    /// $query.Var.columns = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.filters = @(
    /// 	@{
    /// 		# REQUIRED
    /// 		name = $someString
    /// 		# OPTIONAL
    /// 		values = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.groupBy = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.secondaryGroupBy = $someString
    /// # OPTIONAL
    /// $query.Var.aggregations = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.sortBy = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.timezone = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RowConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the DatabaseLogForCluster operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: DatabaseLogForCluster
    /// 
    /// $query = New-RscQueryReport -Operation DatabaseLogForCluster
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	name = $someString
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// 	# OPTIONAL
    /// 	logBackupDelay = $someInt
    /// 	# OPTIONAL
    /// 	limit = $someInt
    /// 	# OPTIONAL
    /// 	offset = $someInt
    /// 	# OPTIONAL
    /// 	effectiveSlaDomainId = $someString
    /// 	# OPTIONAL
    /// 	sortOrder = $someV1QueryLogReportRequestSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryLogReportRequestSortOrder]) for enum values.
    /// 	# OPTIONAL
    /// 	databaseType = $someString
    /// 	# OPTIONAL
    /// 	sortBy = $someV1QueryLogReportRequestSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryLogReportRequestSortBy]) for enum values.
    /// 	# OPTIONAL
    /// 	location = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: DbLogReportSummaryListReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the DatabaseLogingPropertiesForCluster operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: DatabaseLogingPropertiesForCluster
    /// 
    /// $query = New-RscQueryReport -Operation DatabaseLogingPropertiesForCluster
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: DbLogReportProperties
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GenerateCloudDirectTask operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: GenerateCloudDirectTask
    /// 
    /// $query = New-RscQueryReport -Operation GenerateCloudDirectTask
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	taskId = $someString
    /// 	# OPTIONAL
    /// 	clusterId = $someString
    /// 	# OPTIONAL
    /// 	shareFid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GenerateCloudDirectTaskReportReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GenerateNasMigration operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: GenerateNasMigration
    /// 
    /// $query = New-RscQueryReport -Operation GenerateNasMigration
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.hostIds = @(
    /// 	$someString
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: NasMigrationHostDetailConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the HealthCheckError operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: HealthCheckError
    /// 
    /// $query = New-RscQueryReport -Operation HealthCheckError
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	exocomputeConfigId = $someString
    /// 	# OPTIONAL
    /// 	checkType = $someString
    /// 	# OPTIONAL
    /// 	cloudVendor = $someExocomputeCloudType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ExocomputeCloudType]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GetHealthCheckErrorReportReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Objects operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Objects
    /// 
    /// $query = New-RscQueryReport -Operation Objects
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	@{
    /// 		# REQUIRED
    /// 		field = $someReportObjectFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportObjectFilterField]) for enum values.
    /// 		# REQUIRED
    /// 		texts = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.sortBy = $someReportObjectSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportObjectSortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ReportObjectConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the PolarisConfig operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: PolarisConfig
    /// 
    /// $query = New-RscQueryReport -Operation PolarisConfig
    /// 
    /// # REQUIRED
    /// $query.Var.reportID = $someInt
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: PolarisReportConfig
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the PolarisTableIntrospection operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: PolarisTableIntrospection
    /// 
    /// $query = New-RscQueryReport -Operation PolarisTableIntrospection
    /// 
    /// # REQUIRED
    /// $query.Var.tableView = $someTableViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TableViewType]) for enum values.
    /// # REQUIRED
    /// $query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// # OPTIONAL
    /// $query.Var.reportId = $someInt64
    /// # OPTIONAL
    /// $query.Var.formatConfig = @{
    /// 	# OPTIONAL
    /// 	dataSizeFormat = $someDataSizeFormatType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataSizeFormatType]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: PolarisReportTableIntrospection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Polarischema operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Polarischema
    /// 
    /// $query = New-RscQueryReport -Operation Polarischema
    /// 
    /// # REQUIRED
    /// $query.Var.polarisReportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
    /// # REQUIRED
    /// $query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: PolarisReportSchema
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Recovery operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Recovery
    /// 
    /// $query = New-RscQueryReport -Operation Recovery
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	reportId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RecoveryReport
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RscConfigs operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: RscConfigs
    /// 
    /// $query = New-RscQueryReport -Operation RscConfigs
    /// 
    /// # OPTIONAL
    /// $query.Var.polarisReportsFilters = @(
    /// 	@{
    /// 		# REQUIRED
    /// 		field = $somePolarisReportsFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportsFilterType]) for enum values.
    /// 		# OPTIONAL
    /// 		text = $someString
    /// 		# OPTIONAL
    /// 		reportViewTypes = @(
    /// 			$somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
    /// 		)
    /// 		# OPTIONAL
    /// 		reportRooms = @(
    /// 			$someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// 		)
    /// }
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;PolarisReportConfig&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ScheduledReport operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ScheduledReport
    /// 
    /// $query = New-RscQueryReport -Operation ScheduledReport
    /// 
    /// # REQUIRED
    /// $query.Var.id = $someInt
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ScheduledReport
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ScheduledReports operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: ScheduledReports
    /// 
    /// $query = New-RscQueryReport -Operation ScheduledReports
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.filter = @{
    /// 	# OPTIONAL
    /// 	reportId = $someInt
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ScheduledReportConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the SkippedTeamsSite operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: SkippedTeamsSite
    /// 
    /// $query = New-RscQueryReport -Operation SkippedTeamsSite
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	groupIds = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GetSkippedTeamsSiteReportResp
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Sonar operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: Sonar
    /// 
    /// $query = New-RscQueryReport -Operation Sonar
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.sonarReportGroupBy = $someDiscoveryReportGroupBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryReportGroupBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.timeFilter = @{
    /// 	# OPTIONAL
    /// 	endTime = $someString
    /// 	# OPTIONAL
    /// 	startTime = $someString
    /// 	# OPTIONAL
    /// 	timeDuration = $someTimeDuration # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TimeDuration]) for enum values.
    /// 	# OPTIONAL
    /// 	timezone = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: SonarReportConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the SonarContent operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: SonarContent
    /// 
    /// $query = New-RscQueryReport -Operation SonarContent
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.groupBy = $someDiscoveryContentReportGroupBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryContentReportGroupBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someDiscoveryContentReportSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryContentReportSortBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filters = @{
    /// 	# OPTIONAL
    /// 	search = $someString
    /// 	# OPTIONAL
    /// 	policyIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	objectTypes = @(
    /// 		$someHierarchyObjectTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.HierarchyObjectTypeEnum]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	clusterIds = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	applyWhitelists = $someBoolean
    /// 	# OPTIONAL
    /// 	subscriptionIds = @(
    /// 		$someString
    /// 	)
    /// }
    /// # REQUIRED
    /// $query.Var.day = $someString
    /// # REQUIRED
    /// $query.Var.timezone = $someString
    /// # REQUIRED
    /// $query.Var.workloadTypes = @(
    /// 	$someDataGovObjectType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataGovObjectType]) for enum values.
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: SonarContentReportConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the SonarRow operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: SonarRow
    /// 
    /// $query = New-RscQueryReport -Operation SonarRow
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.sortBy = $someDiscoveryReportSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryReportSortBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.endTime = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: SonarReportRowConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TableData operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: TableData
    /// 
    /// $query = New-RscQueryReport -Operation TableData
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # REQUIRED
    /// $query.Var.tableView = $someTableViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TableViewType]) for enum values.
    /// # REQUIRED
    /// $query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filters = @(
    /// 	@{
    /// 		# REQUIRED
    /// 		name = $someString
    /// 		# OPTIONAL
    /// 		values = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.sortBy = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.timezone = $someString
    /// # OPTIONAL
    /// $query.Var.formatConfig = @{
    /// 	# OPTIONAL
    /// 	dataSizeFormat = $someDataSizeFormatType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataSizeFormatType]) for enum values.
    /// }
    /// # OPTIONAL
    /// $query.Var.columns = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.reportId = $someInt
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RowConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TemplatesByCategories operation
    /// of the 'Report' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Report
    /// # API Operation: TemplatesByCategories
    /// 
    /// $query = New-RscQueryReport -Operation TemplatesByCategories
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
    /// 	# OPTIONAL
    /// 	searchTerm = $someString
    /// 	# OPTIONAL
    /// 	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;ReportTemplatesByCategory&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    [CmdletBinding()]
    [Cmdlet(
        "New",
        "RscQueryReport",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscQueryReport : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "ChartData",
                "Chema",
                "CloudDirectEventSeriesTask",
                "CloudDirectJobRecentErrors",
                "ClusterMigrationCount",
                "ClusterMigrationJobStatus",
                "ClusterMigrationStatus",
                "Custom",
                "CustomReports",
                "Data",
                "DatabaseLogForCluster",
                "DatabaseLogingPropertiesForCluster",
                "GenerateCloudDirectTask",
                "GenerateNasMigration",
                "HealthCheckError",
                "Objects",
                "PolarisConfig",
                "PolarisTableIntrospection",
                "Polarischema",
                "Recovery",
                "RscConfigs",
                "ScheduledReport",
                "ScheduledReports",
                "SkippedTeamsSite",
                "Sonar",
                "SonarContent",
                "SonarRow",
                "TableData",
                "TemplatesByCategories",
                IgnoreCase = true)]
        public string Operation { get; set; } = "";

        internal override string GetOperationParameter()
        {
            return this.Operation;
        }

        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            try
            {
                switch(this.GetOp().OpName())
                {
                    case "ChartData":
                        this.ProcessRecord_ChartData();
                        break;
                    case "Chema":
                        this.ProcessRecord_Chema();
                        break;
                    case "CloudDirectEventSeriesTask":
                        this.ProcessRecord_CloudDirectEventSeriesTask();
                        break;
                    case "CloudDirectJobRecentErrors":
                        this.ProcessRecord_CloudDirectJobRecentErrors();
                        break;
                    case "ClusterMigrationCount":
                        this.ProcessRecord_ClusterMigrationCount();
                        break;
                    case "ClusterMigrationJobStatus":
                        this.ProcessRecord_ClusterMigrationJobStatus();
                        break;
                    case "ClusterMigrationStatus":
                        this.ProcessRecord_ClusterMigrationStatus();
                        break;
                    case "Custom":
                        this.ProcessRecord_Custom();
                        break;
                    case "CustomReports":
                        this.ProcessRecord_CustomReports();
                        break;
                    case "Data":
                        this.ProcessRecord_Data();
                        break;
                    case "DatabaseLogForCluster":
                        this.ProcessRecord_DatabaseLogForCluster();
                        break;
                    case "DatabaseLogingPropertiesForCluster":
                        this.ProcessRecord_DatabaseLogingPropertiesForCluster();
                        break;
                    case "GenerateCloudDirectTask":
                        this.ProcessRecord_GenerateCloudDirectTask();
                        break;
                    case "GenerateNasMigration":
                        this.ProcessRecord_GenerateNasMigration();
                        break;
                    case "HealthCheckError":
                        this.ProcessRecord_HealthCheckError();
                        break;
                    case "Objects":
                        this.ProcessRecord_Objects();
                        break;
                    case "PolarisConfig":
                        this.ProcessRecord_PolarisConfig();
                        break;
                    case "PolarisTableIntrospection":
                        this.ProcessRecord_PolarisTableIntrospection();
                        break;
                    case "Polarischema":
                        this.ProcessRecord_Polarischema();
                        break;
                    case "Recovery":
                        this.ProcessRecord_Recovery();
                        break;
                    case "RscConfigs":
                        this.ProcessRecord_RscConfigs();
                        break;
                    case "ScheduledReport":
                        this.ProcessRecord_ScheduledReport();
                        break;
                    case "ScheduledReports":
                        this.ProcessRecord_ScheduledReports();
                        break;
                    case "SkippedTeamsSite":
                        this.ProcessRecord_SkippedTeamsSite();
                        break;
                    case "Sonar":
                        this.ProcessRecord_Sonar();
                        break;
                    case "SonarContent":
                        this.ProcessRecord_SonarContent();
                        break;
                    case "SonarRow":
                        this.ProcessRecord_SonarRow();
                        break;
                    case "TableData":
                        this.ProcessRecord_TableData();
                        break;
                    case "TemplatesByCategories":
                        this.ProcessRecord_TemplatesByCategories();
                        break;
                    default:
                        throw new Exception("Unknown Operation " + this.GetOp().OpName());
                }
           }
           catch (Exception ex)
           {
                ThrowTerminatingException(ex);
           }
        }

        // This parameter set invokes a single graphql operation:
        // reportChartData.
        internal void ProcessRecord_ChartData()
        {
            this._logger.name += " -ChartData";
            // Create new graphql operation reportChartData
            InitQueryReportChartData();
        }

        // This parameter set invokes a single graphql operation:
        // reportSchema.
        internal void ProcessRecord_Chema()
        {
            this._logger.name += " -Chema";
            // Create new graphql operation reportSchema
            InitQueryReportSchema();
        }

        // This parameter set invokes a single graphql operation:
        // cloudDirectEventSeriesTaskReport.
        internal void ProcessRecord_CloudDirectEventSeriesTask()
        {
            this._logger.name += " -CloudDirectEventSeriesTask";
            // Create new graphql operation cloudDirectEventSeriesTaskReport
            InitQueryCloudDirectEventSeriesTaskReport();
        }

        // This parameter set invokes a single graphql operation:
        // cloudDirectJobRecentErrorsReport.
        internal void ProcessRecord_CloudDirectJobRecentErrors()
        {
            this._logger.name += " -CloudDirectJobRecentErrors";
            // Create new graphql operation cloudDirectJobRecentErrorsReport
            InitQueryCloudDirectJobRecentErrorsReport();
        }

        // This parameter set invokes a single graphql operation:
        // clusterReportMigrationCount.
        internal void ProcessRecord_ClusterMigrationCount()
        {
            this._logger.name += " -ClusterMigrationCount";
            // Create new graphql operation clusterReportMigrationCount
            InitQueryClusterReportMigrationCount();
        }

        // This parameter set invokes a single graphql operation:
        // clusterReportMigrationJobStatus.
        internal void ProcessRecord_ClusterMigrationJobStatus()
        {
            this._logger.name += " -ClusterMigrationJobStatus";
            // Create new graphql operation clusterReportMigrationJobStatus
            InitQueryClusterReportMigrationJobStatus();
        }

        // This parameter set invokes a single graphql operation:
        // clusterReportMigrationStatus.
        internal void ProcessRecord_ClusterMigrationStatus()
        {
            this._logger.name += " -ClusterMigrationStatus";
            // Create new graphql operation clusterReportMigrationStatus
            InitQueryClusterReportMigrationStatus();
        }

        // This parameter set invokes a single graphql operation:
        // customReports.
        internal void ProcessRecord_Custom()
        {
            this._logger.name += " -Custom";
            // Create new graphql operation customReports
            InitQueryCustomReports();
        }

        // This parameter set invokes a single graphql operation:
        // allCustomReports.
        internal void ProcessRecord_CustomReports()
        {
            this._logger.name += " -CustomReports";
            // Create new graphql operation allCustomReports
            InitQueryAllCustomReports();
        }

        // This parameter set invokes a single graphql operation:
        // reportData.
        internal void ProcessRecord_Data()
        {
            this._logger.name += " -Data";
            // Create new graphql operation reportData
            InitQueryReportData();
        }

        // This parameter set invokes a single graphql operation:
        // databaseLogReportForCluster.
        internal void ProcessRecord_DatabaseLogForCluster()
        {
            this._logger.name += " -DatabaseLogForCluster";
            // Create new graphql operation databaseLogReportForCluster
            InitQueryDatabaseLogReportForCluster();
        }

        // This parameter set invokes a single graphql operation:
        // databaseLogReportingPropertiesForCluster.
        internal void ProcessRecord_DatabaseLogingPropertiesForCluster()
        {
            this._logger.name += " -DatabaseLogingPropertiesForCluster";
            // Create new graphql operation databaseLogReportingPropertiesForCluster
            InitQueryDatabaseLogReportingPropertiesForCluster();
        }

        // This parameter set invokes a single graphql operation:
        // generateCloudDirectTaskReport.
        internal void ProcessRecord_GenerateCloudDirectTask()
        {
            this._logger.name += " -GenerateCloudDirectTask";
            // Create new graphql operation generateCloudDirectTaskReport
            InitQueryGenerateCloudDirectTaskReport();
        }

        // This parameter set invokes a single graphql operation:
        // generateNasMigrationReport.
        internal void ProcessRecord_GenerateNasMigration()
        {
            this._logger.name += " -GenerateNasMigration";
            // Create new graphql operation generateNasMigrationReport
            InitQueryGenerateNasMigrationReport();
        }

        // This parameter set invokes a single graphql operation:
        // healthCheckErrorReport.
        internal void ProcessRecord_HealthCheckError()
        {
            this._logger.name += " -HealthCheckError";
            // Create new graphql operation healthCheckErrorReport
            InitQueryHealthCheckErrorReport();
        }

        // This parameter set invokes a single graphql operation:
        // reportObjects.
        internal void ProcessRecord_Objects()
        {
            this._logger.name += " -Objects";
            // Create new graphql operation reportObjects
            InitQueryReportObjects();
        }

        // This parameter set invokes a single graphql operation:
        // polarisReportConfig.
        internal void ProcessRecord_PolarisConfig()
        {
            this._logger.name += " -PolarisConfig";
            // Create new graphql operation polarisReportConfig
            InitQueryPolarisReportConfig();
        }

        // This parameter set invokes a single graphql operation:
        // polarisReportTableIntrospection.
        internal void ProcessRecord_PolarisTableIntrospection()
        {
            this._logger.name += " -PolarisTableIntrospection";
            // Create new graphql operation polarisReportTableIntrospection
            InitQueryPolarisReportTableIntrospection();
        }

        // This parameter set invokes a single graphql operation:
        // polarisReportSchema.
        internal void ProcessRecord_Polarischema()
        {
            this._logger.name += " -Polarischema";
            // Create new graphql operation polarisReportSchema
            InitQueryPolarisReportSchema();
        }

        // This parameter set invokes a single graphql operation:
        // recoveryReport.
        internal void ProcessRecord_Recovery()
        {
            this._logger.name += " -Recovery";
            // Create new graphql operation recoveryReport
            InitQueryRecoveryReport();
        }

        // This parameter set invokes a single graphql operation:
        // allRscReportConfigs.
        internal void ProcessRecord_RscConfigs()
        {
            this._logger.name += " -RscConfigs";
            // Create new graphql operation allRscReportConfigs
            InitQueryAllRscReportConfigs();
        }

        // This parameter set invokes a single graphql operation:
        // scheduledReport.
        internal void ProcessRecord_ScheduledReport()
        {
            this._logger.name += " -ScheduledReport";
            // Create new graphql operation scheduledReport
            InitQueryScheduledReport();
        }

        // This parameter set invokes a single graphql operation:
        // scheduledReports.
        internal void ProcessRecord_ScheduledReports()
        {
            this._logger.name += " -ScheduledReports";
            // Create new graphql operation scheduledReports
            InitQueryScheduledReports();
        }

        // This parameter set invokes a single graphql operation:
        // skippedTeamsSiteReport.
        internal void ProcessRecord_SkippedTeamsSite()
        {
            this._logger.name += " -SkippedTeamsSite";
            // Create new graphql operation skippedTeamsSiteReport
            InitQuerySkippedTeamsSiteReport();
        }

        // This parameter set invokes a single graphql operation:
        // sonarReport.
        internal void ProcessRecord_Sonar()
        {
            this._logger.name += " -Sonar";
            // Create new graphql operation sonarReport
            InitQuerySonarReport();
        }

        // This parameter set invokes a single graphql operation:
        // sonarContentReport.
        internal void ProcessRecord_SonarContent()
        {
            this._logger.name += " -SonarContent";
            // Create new graphql operation sonarContentReport
            InitQuerySonarContentReport();
        }

        // This parameter set invokes a single graphql operation:
        // sonarReportRow.
        internal void ProcessRecord_SonarRow()
        {
            this._logger.name += " -SonarRow";
            // Create new graphql operation sonarReportRow
            InitQuerySonarReportRow();
        }

        // This parameter set invokes a single graphql operation:
        // reportTableData.
        internal void ProcessRecord_TableData()
        {
            this._logger.name += " -TableData";
            // Create new graphql operation reportTableData
            InitQueryReportTableData();
        }

        // This parameter set invokes a single graphql operation:
        // allReportTemplatesByCategories.
        internal void ProcessRecord_TemplatesByCategories()
        {
            this._logger.name += " -TemplatesByCategories";
            // Create new graphql operation allReportTemplatesByCategories
            InitQueryAllReportTemplatesByCategories();
        }


        // Create new GraphQL Query:
        // reportChartData(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     chartView: ChartViewType!
        //     chartConfig: ReportChartConfigInput
        //     reportRoom: ReportRoomType! = REPORT_ROOM_NONE
        //     filters: [ReportFilterInput!]
        //     timezone: String
        //   ): ChartDataResult!
        internal void InitQueryReportChartData()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("chartView", "ChartViewType!"),
                Tuple.Create("chartConfig", "ReportChartConfigInput"),
                Tuple.Create("reportRoom", "ReportRoomType!"),
                Tuple.Create("filters", "[ReportFilterInput!]"),
                Tuple.Create("timezone", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryReportChartData",
                "($first: Int,$after: String,$last: Int,$before: String,$chartView: ChartViewType!,$chartConfig: ReportChartConfigInput,$reportRoom: ReportRoomType!,$filters: [ReportFilterInput!],$timezone: String)",
                "ChartDataResult",
                Query.ReportChartData,
                Query.ReportChartDataFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.chartView = $someChartViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ChartViewType]) for enum values.
# OPTIONAL
$query.Var.chartConfig = @{
	# REQUIRED
	reportType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
	# REQUIRED
	attributes = @(
		$someReportAttribute # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportAttribute]) for enum values.
	)
	# REQUIRED
	measures = @(
		$someReportMeasure # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportMeasure]) for enum values.
	)
	# REQUIRED
	chartType = $someChartType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ChartType]) for enum values.
	# OPTIONAL
	gridPosition = @{
		# REQUIRED
		x = $someInt
		# REQUIRED
		y = $someInt
		# REQUIRED
		w = $someInt
		# REQUIRED
		h = $someInt
	}
	# OPTIONAL
	sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
}
# REQUIRED
$query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
# OPTIONAL
$query.Var.filters = @(
	@{
		# REQUIRED
		name = $someString
		# OPTIONAL
		values = @(
			$someString
		)
		# OPTIONAL
		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
}
)
# OPTIONAL
$query.Var.timezone = $someString"
            );
        }

        // Create new GraphQL Query:
        // reportSchema(dataView: DataViewTypeEnum!, timezone: String): ReportSchema!
        internal void InitQueryReportSchema()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("dataView", "DataViewTypeEnum!"),
                Tuple.Create("timezone", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryReportSchema",
                "($dataView: DataViewTypeEnum!,$timezone: String)",
                "ReportSchema",
                Query.ReportSchema,
                Query.ReportSchemaFieldSpec,
                @"# REQUIRED
$query.Var.dataView = $someDataViewTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataViewTypeEnum]) for enum values.
# OPTIONAL
$query.Var.timezone = $someString"
            );
        }

        // Create new GraphQL Query:
        // cloudDirectEventSeriesTaskReport(eventSeriesId: String!, clusterId: UUID!, objectId: UUID!): CloudDirectEventSeriesTaskReportReply!
        internal void InitQueryCloudDirectEventSeriesTaskReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("eventSeriesId", "String!"),
                Tuple.Create("clusterId", "UUID!"),
                Tuple.Create("objectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCloudDirectEventSeriesTaskReport",
                "($eventSeriesId: String!,$clusterId: UUID!,$objectId: UUID!)",
                "CloudDirectEventSeriesTaskReportReply",
                Query.CloudDirectEventSeriesTaskReport,
                Query.CloudDirectEventSeriesTaskReportFieldSpec,
                @"# REQUIRED
$query.Var.eventSeriesId = $someString
# REQUIRED
$query.Var.clusterId = $someString
# REQUIRED
$query.Var.objectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // cloudDirectJobRecentErrorsReport(eventSeriesId: String!, clusterId: UUID!, objectId: UUID!): CloudDirectJobRecentErrorsReportReply!
        internal void InitQueryCloudDirectJobRecentErrorsReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("eventSeriesId", "String!"),
                Tuple.Create("clusterId", "UUID!"),
                Tuple.Create("objectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCloudDirectJobRecentErrorsReport",
                "($eventSeriesId: String!,$clusterId: UUID!,$objectId: UUID!)",
                "CloudDirectJobRecentErrorsReportReply",
                Query.CloudDirectJobRecentErrorsReport,
                Query.CloudDirectJobRecentErrorsReportFieldSpec,
                @"# REQUIRED
$query.Var.eventSeriesId = $someString
# REQUIRED
$query.Var.clusterId = $someString
# REQUIRED
$query.Var.objectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // clusterReportMigrationCount(status: [CdmReportMigrationStatus!], clusterUuid: UUID): ReportsMigrationCount!
        internal void InitQueryClusterReportMigrationCount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("status", "[CdmReportMigrationStatus!]"),
                Tuple.Create("clusterUuid", "UUID"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterReportMigrationCount",
                "($status: [CdmReportMigrationStatus!],$clusterUuid: UUID)",
                "ReportsMigrationCount",
                Query.ClusterReportMigrationCount,
                Query.ClusterReportMigrationCountFieldSpec,
                @"# OPTIONAL
$query.Var.status = @(
	$someCdmReportMigrationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmReportMigrationStatus]) for enum values.
)
# OPTIONAL
$query.Var.clusterUuid = $someString"
            );
        }

        // Create new GraphQL Query:
        // clusterReportMigrationJobStatus(clusterUuid: UUID): ClusterReportMigrationJobStatus!
        internal void InitQueryClusterReportMigrationJobStatus()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("clusterUuid", "UUID"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterReportMigrationJobStatus",
                "($clusterUuid: UUID)",
                "ClusterReportMigrationJobStatus",
                Query.ClusterReportMigrationJobStatus,
                Query.ClusterReportMigrationJobStatusFieldSpec,
                @"# OPTIONAL
$query.Var.clusterUuid = $someString"
            );
        }

        // Create new GraphQL Query:
        // clusterReportMigrationStatus(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     clusterUuid: UUID
        //     status: [CdmReportMigrationStatus!]!
        //   ): ReportMigrationStatusConnection!
        internal void InitQueryClusterReportMigrationStatus()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("clusterUuid", "UUID"),
                Tuple.Create("status", "[CdmReportMigrationStatus!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterReportMigrationStatus",
                "($first: Int,$after: String,$last: Int,$before: String,$clusterUuid: UUID,$status: [CdmReportMigrationStatus!]!)",
                "ReportMigrationStatusConnection",
                Query.ClusterReportMigrationStatus,
                Query.ClusterReportMigrationStatusFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.clusterUuid = $someString
# REQUIRED
$query.Var.status = @(
	$someCdmReportMigrationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmReportMigrationStatus]) for enum values.
)"
            );
        }

        // Create new GraphQL Query:
        // customReports(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     filter: CustomReportsFilter
        //     sortBy: CustomReportSortByField
        //     sortOrder: SortOrder
        //   ): CustomReportInfoConnection!
        internal void InitQueryCustomReports()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("filter", "CustomReportsFilter"),
                Tuple.Create("sortBy", "CustomReportSortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCustomReports",
                "($first: Int,$after: String,$last: Int,$before: String,$filter: CustomReportsFilter,$sortBy: CustomReportSortByField,$sortOrder: SortOrder)",
                "CustomReportInfoConnection",
                Query.CustomReports,
                Query.CustomReportsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.filter = @{
	# OPTIONAL
	searchTerm = $someString
	# OPTIONAL
	reportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
	# OPTIONAL
	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
	# OPTIONAL
	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
	# OPTIONAL
	createdBy = $someString
}
# OPTIONAL
$query.Var.sortBy = $someCustomReportSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CustomReportSortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // allCustomReports(input: AllCustomReportsInput!): [CustomReportInfo!]!
        internal void InitQueryAllCustomReports()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "AllCustomReportsInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllCustomReports",
                "($input: AllCustomReportsInput!)",
                "List<CustomReportInfo>",
                Query.AllCustomReports,
                Query.AllCustomReportsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	searchTerm = $someString
	# OPTIONAL
	reportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
	# OPTIONAL
	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
	# OPTIONAL
	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
	# OPTIONAL
	createdBy = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // reportData(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     dataView: DataViewTypeEnum!
        //     columns: [String!]!
        //     filters: [ReportFilterInput!]
        //     groupBy: [String!]
        //     secondaryGroupBy: String
        //     aggregations: [String!]
        //     sortBy: String
        //     sortOrder: SortOrder
        //     timezone: String
        //   ): RowConnection!
        internal void InitQueryReportData()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("dataView", "DataViewTypeEnum!"),
                Tuple.Create("columns", "[String!]!"),
                Tuple.Create("filters", "[ReportFilterInput!]"),
                Tuple.Create("groupBy", "[String!]"),
                Tuple.Create("secondaryGroupBy", "String"),
                Tuple.Create("aggregations", "[String!]"),
                Tuple.Create("sortBy", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("timezone", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryReportData",
                "($first: Int,$after: String,$last: Int,$before: String,$dataView: DataViewTypeEnum!,$columns: [String!]!,$filters: [ReportFilterInput!],$groupBy: [String!],$secondaryGroupBy: String,$aggregations: [String!],$sortBy: String,$sortOrder: SortOrder,$timezone: String)",
                "RowConnection",
                Query.ReportData,
                Query.ReportDataFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.dataView = $someDataViewTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataViewTypeEnum]) for enum values.
# REQUIRED
$query.Var.columns = @(
	$someString
)
# OPTIONAL
$query.Var.filters = @(
	@{
		# REQUIRED
		name = $someString
		# OPTIONAL
		values = @(
			$someString
		)
		# OPTIONAL
		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
}
)
# OPTIONAL
$query.Var.groupBy = @(
	$someString
)
# OPTIONAL
$query.Var.secondaryGroupBy = $someString
# OPTIONAL
$query.Var.aggregations = @(
	$someString
)
# OPTIONAL
$query.Var.sortBy = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.timezone = $someString"
            );
        }

        // Create new GraphQL Query:
        // databaseLogReportForCluster(input: QueryLogReportInput!): DbLogReportSummaryListReply!
        internal void InitQueryDatabaseLogReportForCluster()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "QueryLogReportInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryDatabaseLogReportForCluster",
                "($input: QueryLogReportInput!)",
                "DbLogReportSummaryListReply",
                Query.DatabaseLogReportForCluster,
                Query.DatabaseLogReportForClusterFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	name = $someString
	# REQUIRED
	clusterUuid = $someString
	# OPTIONAL
	logBackupDelay = $someInt
	# OPTIONAL
	limit = $someInt
	# OPTIONAL
	offset = $someInt
	# OPTIONAL
	effectiveSlaDomainId = $someString
	# OPTIONAL
	sortOrder = $someV1QueryLogReportRequestSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryLogReportRequestSortOrder]) for enum values.
	# OPTIONAL
	databaseType = $someString
	# OPTIONAL
	sortBy = $someV1QueryLogReportRequestSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryLogReportRequestSortBy]) for enum values.
	# OPTIONAL
	location = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // databaseLogReportingPropertiesForCluster(input: QueryReportPropertiesInput!): DbLogReportProperties!
        internal void InitQueryDatabaseLogReportingPropertiesForCluster()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "QueryReportPropertiesInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryDatabaseLogReportingPropertiesForCluster",
                "($input: QueryReportPropertiesInput!)",
                "DbLogReportProperties",
                Query.DatabaseLogReportingPropertiesForCluster,
                Query.DatabaseLogReportingPropertiesForClusterFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	clusterUuid = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // generateCloudDirectTaskReport(input: GenerateCloudDirectTaskReportReq!): GenerateCloudDirectTaskReportReply!
        internal void InitQueryGenerateCloudDirectTaskReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GenerateCloudDirectTaskReportReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGenerateCloudDirectTaskReport",
                "($input: GenerateCloudDirectTaskReportReq!)",
                "GenerateCloudDirectTaskReportReply",
                Query.GenerateCloudDirectTaskReport,
                Query.GenerateCloudDirectTaskReportFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	taskId = $someString
	# OPTIONAL
	clusterId = $someString
	# OPTIONAL
	shareFid = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // generateNasMigrationReport(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     hostIds: [String!]!
        //   ): NasMigrationHostDetailConnection!
        internal void InitQueryGenerateNasMigrationReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("hostIds", "[String!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGenerateNasMigrationReport",
                "($first: Int,$after: String,$last: Int,$before: String,$hostIds: [String!]!)",
                "NasMigrationHostDetailConnection",
                Query.GenerateNasMigrationReport,
                Query.GenerateNasMigrationReportFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.hostIds = @(
	$someString
)"
            );
        }

        // Create new GraphQL Query:
        // healthCheckErrorReport(input: GetHealthCheckErrorReportReq!): GetHealthCheckErrorReportReply!
        internal void InitQueryHealthCheckErrorReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetHealthCheckErrorReportReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryHealthCheckErrorReport",
                "($input: GetHealthCheckErrorReportReq!)",
                "GetHealthCheckErrorReportReply",
                Query.HealthCheckErrorReport,
                Query.HealthCheckErrorReportFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	exocomputeConfigId = $someString
	# OPTIONAL
	checkType = $someString
	# OPTIONAL
	cloudVendor = $someExocomputeCloudType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ExocomputeCloudType]) for enum values.
}"
            );
        }

        // Create new GraphQL Query:
        // reportObjects(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     filter: [ReportObjectFilterInput!]
        //     sortBy: ReportObjectSortByField
        //     sortOrder: SortOrder
        //   ): ReportObjectConnection!
        internal void InitQueryReportObjects()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("filter", "[ReportObjectFilterInput!]"),
                Tuple.Create("sortBy", "ReportObjectSortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryReportObjects",
                "($first: Int,$after: String,$last: Int,$before: String,$filter: [ReportObjectFilterInput!],$sortBy: ReportObjectSortByField,$sortOrder: SortOrder)",
                "ReportObjectConnection",
                Query.ReportObjects,
                Query.ReportObjectsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.filter = @(
	@{
		# REQUIRED
		field = $someReportObjectFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportObjectFilterField]) for enum values.
		# REQUIRED
		texts = @(
			$someString
		)
}
)
# OPTIONAL
$query.Var.sortBy = $someReportObjectSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportObjectSortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // polarisReportConfig(reportID: Int!): PolarisReportConfig!
        internal void InitQueryPolarisReportConfig()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("reportID", "Int!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryPolarisReportConfig",
                "($reportID: Int!)",
                "PolarisReportConfig",
                Query.PolarisReportConfig,
                Query.PolarisReportConfigFieldSpec,
                @"# REQUIRED
$query.Var.reportID = $someInt"
            );
        }

        // Create new GraphQL Query:
        // polarisReportTableIntrospection(
        //     tableView: TableViewType!
        //     reportRoom: ReportRoomType! = REPORT_ROOM_NONE
        //     reportId: Long
        //     formatConfig: FormatInput
        //   ): PolarisReportTableIntrospection!
        internal void InitQueryPolarisReportTableIntrospection()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("tableView", "TableViewType!"),
                Tuple.Create("reportRoom", "ReportRoomType!"),
                Tuple.Create("reportId", "Long"),
                Tuple.Create("formatConfig", "FormatInput"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryPolarisReportTableIntrospection",
                "($tableView: TableViewType!,$reportRoom: ReportRoomType!,$reportId: Long,$formatConfig: FormatInput)",
                "PolarisReportTableIntrospection",
                Query.PolarisReportTableIntrospection,
                Query.PolarisReportTableIntrospectionFieldSpec,
                @"# REQUIRED
$query.Var.tableView = $someTableViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TableViewType]) for enum values.
# REQUIRED
$query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
# OPTIONAL
$query.Var.reportId = $someInt64
# OPTIONAL
$query.Var.formatConfig = @{
	# OPTIONAL
	dataSizeFormat = $someDataSizeFormatType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataSizeFormatType]) for enum values.
}"
            );
        }

        // Create new GraphQL Query:
        // polarisReportSchema(polarisReportViewType: PolarisReportViewType!, reportRoom: ReportRoomType! = REPORT_ROOM_NONE): PolarisReportSchema!
        internal void InitQueryPolarisReportSchema()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("polarisReportViewType", "PolarisReportViewType!"),
                Tuple.Create("reportRoom", "ReportRoomType!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryPolarisReportSchema",
                "($polarisReportViewType: PolarisReportViewType!,$reportRoom: ReportRoomType!)",
                "PolarisReportSchema",
                Query.PolarisReportSchema,
                Query.PolarisReportSchemaFieldSpec,
                @"# REQUIRED
$query.Var.polarisReportViewType = $somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
# REQUIRED
$query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // recoveryReport(input: RecoveryReportInput!): RecoveryReport!
        internal void InitQueryRecoveryReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RecoveryReportInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryRecoveryReport",
                "($input: RecoveryReportInput!)",
                "RecoveryReport",
                Query.RecoveryReport,
                Query.RecoveryReportFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	reportId = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // allRscReportConfigs(polarisReportsFilters: [PolarisReportsFilterInput!]): [PolarisReportConfig!]!
        internal void InitQueryAllRscReportConfigs()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("polarisReportsFilters", "[PolarisReportsFilterInput!]"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllRscReportConfigs",
                "($polarisReportsFilters: [PolarisReportsFilterInput!])",
                "List<PolarisReportConfig>",
                Query.AllRscReportConfigs,
                Query.AllRscReportConfigsFieldSpec,
                @"# OPTIONAL
$query.Var.polarisReportsFilters = @(
	@{
		# REQUIRED
		field = $somePolarisReportsFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportsFilterType]) for enum values.
		# OPTIONAL
		text = $someString
		# OPTIONAL
		reportViewTypes = @(
			$somePolarisReportViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PolarisReportViewType]) for enum values.
		)
		# OPTIONAL
		reportRooms = @(
			$someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
		)
}
)"
            );
        }

        // Create new GraphQL Query:
        // scheduledReport(id: Int!): ScheduledReport
        internal void InitQueryScheduledReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("id", "Int!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryScheduledReport",
                "($id: Int!)",
                "ScheduledReport",
                Query.ScheduledReport,
                Query.ScheduledReportFieldSpec,
                @"# REQUIRED
$query.Var.id = $someInt"
            );
        }

        // Create new GraphQL Query:
        // scheduledReports(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     filter: ScheduledReportFilterInput
        //   ): ScheduledReportConnection!
        internal void InitQueryScheduledReports()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("filter", "ScheduledReportFilterInput"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryScheduledReports",
                "($first: Int,$after: String,$last: Int,$before: String,$filter: ScheduledReportFilterInput)",
                "ScheduledReportConnection",
                Query.ScheduledReports,
                Query.ScheduledReportsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.filter = @{
	# OPTIONAL
	reportId = $someInt
}"
            );
        }

        // Create new GraphQL Query:
        // skippedTeamsSiteReport(input: GetSkippedTeamsSiteReportReq!): GetSkippedTeamsSiteReportResp!
        internal void InitQuerySkippedTeamsSiteReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetSkippedTeamsSiteReportReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QuerySkippedTeamsSiteReport",
                "($input: GetSkippedTeamsSiteReportReq!)",
                "GetSkippedTeamsSiteReportResp",
                Query.SkippedTeamsSiteReport,
                Query.SkippedTeamsSiteReportFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	groupIds = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Query:
        // sonarReport(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sonarReportGroupBy: DiscoveryReportGroupBy!
        //     filter: [String!]
        //     timeFilter: TimeFilterInput
        //   ): SonarReportConnection!
        internal void InitQuerySonarReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sonarReportGroupBy", "DiscoveryReportGroupBy!"),
                Tuple.Create("filter", "[String!]"),
                Tuple.Create("timeFilter", "TimeFilterInput"),
            };
            Initialize(
                argDefs,
                "query",
                "QuerySonarReport",
                "($first: Int,$after: String,$last: Int,$before: String,$sonarReportGroupBy: DiscoveryReportGroupBy!,$filter: [String!],$timeFilter: TimeFilterInput)",
                "SonarReportConnection",
                Query.SonarReport,
                Query.SonarReportFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.sonarReportGroupBy = $someDiscoveryReportGroupBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryReportGroupBy]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	$someString
)
# OPTIONAL
$query.Var.timeFilter = @{
	# OPTIONAL
	endTime = $someString
	# OPTIONAL
	startTime = $someString
	# OPTIONAL
	timeDuration = $someTimeDuration # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TimeDuration]) for enum values.
	# OPTIONAL
	timezone = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // sonarContentReport(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     groupBy: DiscoveryContentReportGroupBy!
        //     sortBy: DiscoveryContentReportSortBy
        //     sortOrder: SortOrder
        //     filters: SonarContentReportFilter
        //     day: String!
        //     timezone: String!
        //     workloadTypes: [DataGovObjectType!]! = []
        //   ): SonarContentReportConnection!
        internal void InitQuerySonarContentReport()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("groupBy", "DiscoveryContentReportGroupBy!"),
                Tuple.Create("sortBy", "DiscoveryContentReportSortBy"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("filters", "SonarContentReportFilter"),
                Tuple.Create("day", "String!"),
                Tuple.Create("timezone", "String!"),
                Tuple.Create("workloadTypes", "[DataGovObjectType!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QuerySonarContentReport",
                "($first: Int,$after: String,$last: Int,$before: String,$groupBy: DiscoveryContentReportGroupBy!,$sortBy: DiscoveryContentReportSortBy,$sortOrder: SortOrder,$filters: SonarContentReportFilter,$day: String!,$timezone: String!,$workloadTypes: [DataGovObjectType!]!)",
                "SonarContentReportConnection",
                Query.SonarContentReport,
                Query.SonarContentReportFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.groupBy = $someDiscoveryContentReportGroupBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryContentReportGroupBy]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someDiscoveryContentReportSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryContentReportSortBy]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.filters = @{
	# OPTIONAL
	search = $someString
	# OPTIONAL
	policyIds = @(
		$someString
	)
	# REQUIRED
	objectTypes = @(
		$someHierarchyObjectTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.HierarchyObjectTypeEnum]) for enum values.
	)
	# OPTIONAL
	clusterIds = @(
		$someString
	)
	# OPTIONAL
	applyWhitelists = $someBoolean
	# OPTIONAL
	subscriptionIds = @(
		$someString
	)
}
# REQUIRED
$query.Var.day = $someString
# REQUIRED
$query.Var.timezone = $someString
# REQUIRED
$query.Var.workloadTypes = @(
	$someDataGovObjectType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataGovObjectType]) for enum values.
)"
            );
        }

        // Create new GraphQL Query:
        // sonarReportRow(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortBy: DiscoveryReportSortBy
        //     sortOrder: SortOrder
        //     filter: [String!]
        //     endTime: String
        //   ): SonarReportRowConnection!
        internal void InitQuerySonarReportRow()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortBy", "DiscoveryReportSortBy"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("filter", "[String!]"),
                Tuple.Create("endTime", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QuerySonarReportRow",
                "($first: Int,$after: String,$last: Int,$before: String,$sortBy: DiscoveryReportSortBy,$sortOrder: SortOrder,$filter: [String!],$endTime: String)",
                "SonarReportRowConnection",
                Query.SonarReportRow,
                Query.SonarReportRowFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortBy = $someDiscoveryReportSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DiscoveryReportSortBy]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	$someString
)
# OPTIONAL
$query.Var.endTime = $someString"
            );
        }

        // Create new GraphQL Query:
        // reportTableData(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     tableView: TableViewType!
        //     reportRoom: ReportRoomType! = REPORT_ROOM_NONE
        //     filters: [ReportFilterInput!]
        //     sortBy: String
        //     sortOrder: SortOrder
        //     timezone: String
        //     formatConfig: FormatInput
        //     columns: [String!]
        //     reportId: Int
        //   ): RowConnection!
        internal void InitQueryReportTableData()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("tableView", "TableViewType!"),
                Tuple.Create("reportRoom", "ReportRoomType!"),
                Tuple.Create("filters", "[ReportFilterInput!]"),
                Tuple.Create("sortBy", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("timezone", "String"),
                Tuple.Create("formatConfig", "FormatInput"),
                Tuple.Create("columns", "[String!]"),
                Tuple.Create("reportId", "Int"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryReportTableData",
                "($first: Int,$after: String,$last: Int,$before: String,$tableView: TableViewType!,$reportRoom: ReportRoomType!,$filters: [ReportFilterInput!],$sortBy: String,$sortOrder: SortOrder,$timezone: String,$formatConfig: FormatInput,$columns: [String!],$reportId: Int)",
                "RowConnection",
                Query.ReportTableData,
                Query.ReportTableDataFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.tableView = $someTableViewType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TableViewType]) for enum values.
# REQUIRED
$query.Var.reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
# OPTIONAL
$query.Var.filters = @(
	@{
		# REQUIRED
		name = $someString
		# OPTIONAL
		values = @(
			$someString
		)
		# OPTIONAL
		operator = $someFilterOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilterOperator]) for enum values.
}
)
# OPTIONAL
$query.Var.sortBy = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.timezone = $someString
# OPTIONAL
$query.Var.formatConfig = @{
	# OPTIONAL
	dataSizeFormat = $someDataSizeFormatType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DataSizeFormatType]) for enum values.
}
# OPTIONAL
$query.Var.columns = @(
	$someString
)
# OPTIONAL
$query.Var.reportId = $someInt"
            );
        }

        // Create new GraphQL Query:
        // allReportTemplatesByCategories(input: AllReportTemplatesByCategoriesInput!): [ReportTemplatesByCategory!]!
        internal void InitQueryAllReportTemplatesByCategories()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "AllReportTemplatesByCategoriesInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllReportTemplatesByCategories",
                "($input: AllReportTemplatesByCategoriesInput!)",
                "List<ReportTemplatesByCategory>",
                Query.AllReportTemplatesByCategories,
                Query.AllReportTemplatesByCategoriesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	reportCategory = $someReportCategory # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportCategory]) for enum values.
	# OPTIONAL
	searchTerm = $someString
	# OPTIONAL
	reportRoom = $someReportRoomType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ReportRoomType]) for enum values.
}"
            );
        }


    } // class New_RscQueryReport
}