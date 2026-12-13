// New-RscQueryArchival.cs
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
    /// Create a new RscQuery object for any of the 23
    /// operations in the 'Archival' API domain:
    /// ArchivalPerObjectInfo, BandwidthStats, CnpGroupsEncryptionDetails, Entities, FailoverGroupLocations, FeaturePermissionForDataCenterRoleBased, HierarchyObjectRecoveryTarget, IsTotpMandatoryInTargetVersion, LocationEncryptionDetails, LocationForecastRefreshStatus, LocationForecasts, LocationLag, LocationsForFailoverGroup, Migration, OktaCrossTenantTargetValidation, PerObjectInfo, RcsLocationsConsumptionStats, ReaderInfo, StorageUsage, Target, TargetMapping, TargetMappings, or Targets.
    /// </summary>
    /// <description>
    /// New-RscQueryArchival creates a new
    /// query object for operations
    /// in the 'Archival' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 23 operations
    /// in the 'Archival' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: ArchivalPerObjectInfo, BandwidthStats, CnpGroupsEncryptionDetails, Entities, FailoverGroupLocations, FeaturePermissionForDataCenterRoleBased, HierarchyObjectRecoveryTarget, IsTotpMandatoryInTargetVersion, LocationEncryptionDetails, LocationForecastRefreshStatus, LocationForecasts, LocationLag, LocationsForFailoverGroup, Migration, OktaCrossTenantTargetValidation, PerObjectInfo, RcsLocationsConsumptionStats, ReaderInfo, StorageUsage, Target, TargetMapping, TargetMappings, or Targets.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryArchival -ArchivalPerObjectInfo).Info().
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
    /// (New-RscQueryArchival -ArchivalPerObjectInfo).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the ArchivalPerObjectInfo operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: ArchivalPerObjectInfo
    /// 
    /// $query = New-RscQueryArchival -Operation ArchivalPerObjectInfo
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
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someArchivalPerObjectInfoSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoSortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	@{
    /// 		# OPTIONAL
    /// 		field = $someArchivalPerObjectInfoFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoFilterField]) for enum values.
    /// 		# OPTIONAL
    /// 		values = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # REQUIRED
    /// $query.Var.activeOnly = $someBoolean
    /// # REQUIRED
    /// $query.Var.useCase = $someArchivalEntityUseCaseType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityUseCaseType]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalObjectInfoConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the BandwidthStats operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: BandwidthStats
    /// 
    /// $query = New-RscQueryArchival -Operation BandwidthStats
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	bandwidthType = $someArchivalBandwidthStatsRequestType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalBandwidthStatsRequestType]) for enum values.
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// 	# OPTIONAL
    /// 	dataLocationId = $someString
    /// 	# OPTIONAL
    /// 	range = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalBandwidthStatsReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CnpGroupsEncryptionDetails operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: CnpGroupsEncryptionDetails
    /// 
    /// $query = New-RscQueryArchival -Operation CnpGroupsEncryptionDetails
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
    /// $query.Var.nameSearchPrefix = $someString
    /// # OPTIONAL
    /// $query.Var.cloudTypeFilter = @(
    /// 	$someTargetType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetType]) for enum values.
    /// )
    /// # OPTIONAL
    /// $query.Var.sortBy = $someQueryArchivalLocationsEncryptionDetailsSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.QueryArchivalLocationsEncryptionDetailsSortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CnpArchivalGroupEncryptionDetailsConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Entities operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: Entities
    /// 
    /// $query = New-RscQueryArchival -Operation Entities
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
    /// 		# OPTIONAL
    /// 		field = $someArchivalEntityQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityQueryFilterField]) for enum values.
    /// 		# OPTIONAL
    /// 		textList = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.sortBy = $someArchivalEntityQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityQuerySortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalEntityConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the FailoverGroupLocations operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: FailoverGroupLocations
    /// 
    /// $query = New-RscQueryArchival -Operation FailoverGroupLocations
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
    /// $query.Var.failoverGroupId = $someString
    /// # OPTIONAL
    /// $query.Var.filter = @{
    /// 	# OPTIONAL
    /// 	sourceLocationName = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	targetLocationName = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: FailoverGroupArchivalLocationConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the FeaturePermissionForDataCenterRoleBased operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: FeaturePermissionForDataCenterRoleBased
    /// 
    /// $query = New-RscQueryArchival -Operation FeaturePermissionForDataCenterRoleBased
    /// 
    /// # REQUIRED
    /// $query.Var.permissionsGroups = @(
    /// 	$somePermissionsGroup # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PermissionsGroup]) for enum values.
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: FeaturePermission
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the HierarchyObjectRecoveryTarget operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: HierarchyObjectRecoveryTarget
    /// 
    /// $query = New-RscQueryArchival -Operation HierarchyObjectRecoveryTarget
    /// 
    /// # REQUIRED
    /// $query.Var.fid = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: HierarchyObject
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the IsTotpMandatoryInTargetVersion operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: IsTotpMandatoryInTargetVersion
    /// 
    /// $query = New-RscQueryArchival -Operation IsTotpMandatoryInTargetVersion
    /// 
    /// # REQUIRED
    /// $query.Var.version = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: System.Boolean
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LocationEncryptionDetails operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: LocationEncryptionDetails
    /// 
    /// $query = New-RscQueryArchival -Operation LocationEncryptionDetails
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
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.nameSearchPrefix = $someString
    /// # OPTIONAL
    /// $query.Var.sortBy = $someQueryArchivalLocationsEncryptionDetailsSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.QueryArchivalLocationsEncryptionDetailsSortByField]) for enum values.
    /// # REQUIRED
    /// $query.Var.archivalLocationRekeyStatusFilterArg = @(
    /// 	$someArchivalLocationEncryptionJobStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionJobStatus]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.archivalLocationRotationStatusFilterArg = @(
    /// 	$someArchivalLocationEncryptionJobStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionJobStatus]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.archivalLocationKeyTypeFilterArg = @(
    /// 	$someArchivalLocationEncryptionKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionKeyType]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.archivalLocationEncryptionStatusFilterArg = @(
    /// 	$someArchivalLocationEncryptionStatusFilter # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionStatusFilter]) for enum values.
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalLocationEncryptionDetailsConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LocationForecastRefreshStatus operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: LocationForecastRefreshStatus
    /// 
    /// $query = New-RscQueryArchival -Operation LocationForecastRefreshStatus
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalLocationForecastRefreshStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LocationForecasts operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: LocationForecasts
    /// 
    /// $query = New-RscQueryArchival -Operation LocationForecasts
    /// 
    /// # REQUIRED
    /// $query.Var.locationIds = @(
    /// 	$someString
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;ArchivalLocationForecast&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LocationLag operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: LocationLag
    /// 
    /// $query = New-RscQueryArchival -Operation LocationLag
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	locationId = $someString
    /// 	# OPTIONAL
    /// 	lookBackWindow = $someLookBackWindow # Call [Enum]::GetValues([RubrikSecurityCloud.Types.LookBackWindow]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;ArchivalLag&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LocationsForFailoverGroup operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: LocationsForFailoverGroup
    /// 
    /// $query = New-RscQueryArchival -Operation LocationsForFailoverGroup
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
    /// $query.Var.primaryClusterId = $someString
    /// # REQUIRED
    /// $query.Var.secondaryClusterId = $someString
    /// # OPTIONAL
    /// $query.Var.filter = @{
    /// 	# OPTIONAL
    /// 	locationType = @(
    /// 		$someTargetType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	locationStatus = @(
    /// 		$someArchivalLocationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationStatus]) for enum values.
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalLocationForFailoverGroupConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Migration operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: Migration
    /// 
    /// $query = New-RscQueryArchival -Operation Migration
    /// 
    /// # REQUIRED
    /// $query.Var.sourceLocationId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalMigrationInfo
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the OktaCrossTenantTargetValidation operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: OktaCrossTenantTargetValidation
    /// 
    /// $query = New-RscQueryArchival -Operation OktaCrossTenantTargetValidation
    /// 
    /// # REQUIRED
    /// $query.Var.destinationOrgId = $someString
    /// # REQUIRED
    /// $query.Var.snapshotId = $someString
    /// # OPTIONAL
    /// $query.Var.isWorkflowsRecovery = $someBoolean
    /// # OPTIONAL
    /// $query.Var.recoveryType = $someOktaCrossTenantRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.OktaCrossTenantRecoveryType]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ValidateOktaCrossTenantTargetReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the PerObjectInfo operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: PerObjectInfo
    /// 
    /// $query = New-RscQueryArchival -Operation PerObjectInfo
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
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someArchivalPerObjectInfoSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoSortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	@{
    /// 		# OPTIONAL
    /// 		field = $someArchivalPerObjectInfoFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoFilterField]) for enum values.
    /// 		# OPTIONAL
    /// 		values = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # REQUIRED
    /// $query.Var.input = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ArchivalObjectInfoConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RcsLocationsConsumptionStats operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: RcsLocationsConsumptionStats
    /// 
    /// $query = New-RscQueryArchival -Operation RcsLocationsConsumptionStats
    /// 
    /// # REQUIRED
    /// $query.Var.rcsAzureTargetConsumptionStatsRequest = @{
    /// 	# REQUIRED
    /// 	locationIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	metricName = $someRcsConsumptionMetricNameType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RcsConsumptionMetricNameType]) for enum values.
    /// 	# OPTIONAL
    /// 	doForecasting = $someBoolean
    /// 	# OPTIONAL
    /// 	retrieveConsumptionHistory = $someBoolean
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RcsAzureArchivalLocationsConsumptionStatsOutput
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ReaderInfo operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: ReaderInfo
    /// 
    /// $query = New-RscQueryArchival -Operation ReaderInfo
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GetArchivalReaderInfoResp
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the StorageUsage operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: StorageUsage
    /// 
    /// $query = New-RscQueryArchival -Operation StorageUsage
    /// 
    /// # REQUIRED
    /// $query.Var.input = $someString
    /// # OPTIONAL
    /// $query.Var.lookBackWindow = $someLookBackWindow # Call [Enum]::GetValues([RubrikSecurityCloud.Types.LookBackWindow]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;ArchivalStorageUsage&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Target operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: Target
    /// 
    /// $query = New-RscQueryArchival -Operation Target
    /// 
    /// # REQUIRED
    /// $query.Var.input = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: Target
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TargetMapping operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: TargetMapping
    /// 
    /// $query = New-RscQueryArchival -Operation TargetMapping
    /// 
    /// # REQUIRED
    /// $query.Var.targetMappingId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: TargetMapping
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TargetMappings operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: TargetMappings
    /// 
    /// $query = New-RscQueryArchival -Operation TargetMappings
    /// 
    /// # OPTIONAL
    /// $query.Var.sortBy = $someArchivalGroupQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalGroupQuerySortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	@{
    /// 		# OPTIONAL
    /// 		field = $someTargetMappingQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetMappingQueryFilterField]) for enum values.
    /// 		# OPTIONAL
    /// 		text = $someString
    /// 		# OPTIONAL
    /// 		textList = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.contextFilter = $someContextFilterTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ContextFilterTypeEnum]) for enum values.
    /// # OPTIONAL
    /// $query.Var.isRcsStatsRequired = $someBoolean
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;TargetMapping&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Targets operation
    /// of the 'Archival' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Archival
    /// # API Operation: Targets
    /// 
    /// $query = New-RscQueryArchival -Operation Targets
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
    /// $query.Var.sortBy = $someArchivalLocationQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationQuerySortByField]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.filter = @(
    /// 	@{
    /// 		# OPTIONAL
    /// 		field = $someTargetQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetQueryFilterField]) for enum values.
    /// 		# OPTIONAL
    /// 		text = $someString
    /// 		# OPTIONAL
    /// 		textList = @(
    /// 			$someString
    /// 		)
    /// }
    /// )
    /// # OPTIONAL
    /// $query.Var.contextFilter = $someContextFilterTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ContextFilterTypeEnum]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: TargetConnection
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
        "RscQueryArchival",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscQueryArchival : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "ArchivalPerObjectInfo",
                "BandwidthStats",
                "CnpGroupsEncryptionDetails",
                "Entities",
                "FailoverGroupLocations",
                "FeaturePermissionForDataCenterRoleBased",
                "HierarchyObjectRecoveryTarget",
                "IsTotpMandatoryInTargetVersion",
                "LocationEncryptionDetails",
                "LocationForecastRefreshStatus",
                "LocationForecasts",
                "LocationLag",
                "LocationsForFailoverGroup",
                "Migration",
                "OktaCrossTenantTargetValidation",
                "PerObjectInfo",
                "RcsLocationsConsumptionStats",
                "ReaderInfo",
                "StorageUsage",
                "Target",
                "TargetMapping",
                "TargetMappings",
                "Targets",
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
                    case "ArchivalPerObjectInfo":
                        this.ProcessRecord_ArchivalPerObjectInfo();
                        break;
                    case "BandwidthStats":
                        this.ProcessRecord_BandwidthStats();
                        break;
                    case "CnpGroupsEncryptionDetails":
                        this.ProcessRecord_CnpGroupsEncryptionDetails();
                        break;
                    case "Entities":
                        this.ProcessRecord_Entities();
                        break;
                    case "FailoverGroupLocations":
                        this.ProcessRecord_FailoverGroupLocations();
                        break;
                    case "FeaturePermissionForDataCenterRoleBased":
                        this.ProcessRecord_FeaturePermissionForDataCenterRoleBased();
                        break;
                    case "HierarchyObjectRecoveryTarget":
                        this.ProcessRecord_HierarchyObjectRecoveryTarget();
                        break;
                    case "IsTotpMandatoryInTargetVersion":
                        this.ProcessRecord_IsTotpMandatoryInTargetVersion();
                        break;
                    case "LocationEncryptionDetails":
                        this.ProcessRecord_LocationEncryptionDetails();
                        break;
                    case "LocationForecastRefreshStatus":
                        this.ProcessRecord_LocationForecastRefreshStatus();
                        break;
                    case "LocationForecasts":
                        this.ProcessRecord_LocationForecasts();
                        break;
                    case "LocationLag":
                        this.ProcessRecord_LocationLag();
                        break;
                    case "LocationsForFailoverGroup":
                        this.ProcessRecord_LocationsForFailoverGroup();
                        break;
                    case "Migration":
                        this.ProcessRecord_Migration();
                        break;
                    case "OktaCrossTenantTargetValidation":
                        this.ProcessRecord_OktaCrossTenantTargetValidation();
                        break;
                    case "PerObjectInfo":
                        this.ProcessRecord_PerObjectInfo();
                        break;
                    case "RcsLocationsConsumptionStats":
                        this.ProcessRecord_RcsLocationsConsumptionStats();
                        break;
                    case "ReaderInfo":
                        this.ProcessRecord_ReaderInfo();
                        break;
                    case "StorageUsage":
                        this.ProcessRecord_StorageUsage();
                        break;
                    case "Target":
                        this.ProcessRecord_Target();
                        break;
                    case "TargetMapping":
                        this.ProcessRecord_TargetMapping();
                        break;
                    case "TargetMappings":
                        this.ProcessRecord_TargetMappings();
                        break;
                    case "Targets":
                        this.ProcessRecord_Targets();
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
        // allArchivalPerObjectInfo.
        internal void ProcessRecord_ArchivalPerObjectInfo()
        {
            this._logger.name += " -ArchivalPerObjectInfo";
            // Create new graphql operation allArchivalPerObjectInfo
            InitQueryAllArchivalPerObjectInfo();
        }

        // This parameter set invokes a single graphql operation:
        // archivalBandwidthStats.
        internal void ProcessRecord_BandwidthStats()
        {
            this._logger.name += " -BandwidthStats";
            // Create new graphql operation archivalBandwidthStats
            InitQueryArchivalBandwidthStats();
        }

        // This parameter set invokes a single graphql operation:
        // cnpArchivalGroupsEncryptionDetails.
        internal void ProcessRecord_CnpGroupsEncryptionDetails()
        {
            this._logger.name += " -CnpGroupsEncryptionDetails";
            // Create new graphql operation cnpArchivalGroupsEncryptionDetails
            InitQueryCnpArchivalGroupsEncryptionDetails();
        }

        // This parameter set invokes a single graphql operation:
        // archivalEntities.
        internal void ProcessRecord_Entities()
        {
            this._logger.name += " -Entities";
            // Create new graphql operation archivalEntities
            InitQueryArchivalEntities();
        }

        // This parameter set invokes a single graphql operation:
        // failoverGroupArchivalLocations.
        internal void ProcessRecord_FailoverGroupLocations()
        {
            this._logger.name += " -FailoverGroupLocations";
            // Create new graphql operation failoverGroupArchivalLocations
            InitQueryFailoverGroupArchivalLocations();
        }

        // This parameter set invokes a single graphql operation:
        // featurePermissionForDataCenterRoleBasedArchival.
        internal void ProcessRecord_FeaturePermissionForDataCenterRoleBased()
        {
            this._logger.name += " -FeaturePermissionForDataCenterRoleBased";
            // Create new graphql operation featurePermissionForDataCenterRoleBasedArchival
            InitQueryFeaturePermissionForDataCenterRoleBasedArchival();
        }

        // This parameter set invokes a single graphql operation:
        // hierarchyObjectRecoveryTarget.
        internal void ProcessRecord_HierarchyObjectRecoveryTarget()
        {
            this._logger.name += " -HierarchyObjectRecoveryTarget";
            // Create new graphql operation hierarchyObjectRecoveryTarget
            InitQueryHierarchyObjectRecoveryTarget();
        }

        // This parameter set invokes a single graphql operation:
        // isTotpMandatoryInTargetVersion.
        internal void ProcessRecord_IsTotpMandatoryInTargetVersion()
        {
            this._logger.name += " -IsTotpMandatoryInTargetVersion";
            // Create new graphql operation isTotpMandatoryInTargetVersion
            InitQueryIsTotpMandatoryInTargetVersion();
        }

        // This parameter set invokes a single graphql operation:
        // archivalLocationEncryptionDetails.
        internal void ProcessRecord_LocationEncryptionDetails()
        {
            this._logger.name += " -LocationEncryptionDetails";
            // Create new graphql operation archivalLocationEncryptionDetails
            InitQueryArchivalLocationEncryptionDetails();
        }

        // This parameter set invokes a single graphql operation:
        // archivalLocationForecastRefreshStatus.
        internal void ProcessRecord_LocationForecastRefreshStatus()
        {
            this._logger.name += " -LocationForecastRefreshStatus";
            // Create new graphql operation archivalLocationForecastRefreshStatus
            InitQueryArchivalLocationForecastRefreshStatus();
        }

        // This parameter set invokes a single graphql operation:
        // allArchivalLocationForecasts.
        internal void ProcessRecord_LocationForecasts()
        {
            this._logger.name += " -LocationForecasts";
            // Create new graphql operation allArchivalLocationForecasts
            InitQueryAllArchivalLocationForecasts();
        }

        // This parameter set invokes a single graphql operation:
        // allLocationArchivalLag.
        internal void ProcessRecord_LocationLag()
        {
            this._logger.name += " -LocationLag";
            // Create new graphql operation allLocationArchivalLag
            InitQueryAllLocationArchivalLag();
        }

        // This parameter set invokes a single graphql operation:
        // archivalLocationsForFailoverGroup.
        internal void ProcessRecord_LocationsForFailoverGroup()
        {
            this._logger.name += " -LocationsForFailoverGroup";
            // Create new graphql operation archivalLocationsForFailoverGroup
            InitQueryArchivalLocationsForFailoverGroup();
        }

        // This parameter set invokes a single graphql operation:
        // archivalMigration.
        internal void ProcessRecord_Migration()
        {
            this._logger.name += " -Migration";
            // Create new graphql operation archivalMigration
            InitQueryArchivalMigration();
        }

        // This parameter set invokes a single graphql operation:
        // oktaCrossTenantTargetValidation.
        internal void ProcessRecord_OktaCrossTenantTargetValidation()
        {
            this._logger.name += " -OktaCrossTenantTargetValidation";
            // Create new graphql operation oktaCrossTenantTargetValidation
            InitQueryOktaCrossTenantTargetValidation();
        }

        // This parameter set invokes a single graphql operation:
        // archivalPerObjectInfo.
        internal void ProcessRecord_PerObjectInfo()
        {
            this._logger.name += " -PerObjectInfo";
            // Create new graphql operation archivalPerObjectInfo
            InitQueryArchivalPerObjectInfo();
        }

        // This parameter set invokes a single graphql operation:
        // rcsArchivalLocationsConsumptionStats.
        internal void ProcessRecord_RcsLocationsConsumptionStats()
        {
            this._logger.name += " -RcsLocationsConsumptionStats";
            // Create new graphql operation rcsArchivalLocationsConsumptionStats
            InitQueryRcsArchivalLocationsConsumptionStats();
        }

        // This parameter set invokes a single graphql operation:
        // archivalReaderInfo.
        internal void ProcessRecord_ReaderInfo()
        {
            this._logger.name += " -ReaderInfo";
            // Create new graphql operation archivalReaderInfo
            InitQueryArchivalReaderInfo();
        }

        // This parameter set invokes a single graphql operation:
        // archivalStorageUsage.
        internal void ProcessRecord_StorageUsage()
        {
            this._logger.name += " -StorageUsage";
            // Create new graphql operation archivalStorageUsage
            InitQueryArchivalStorageUsage();
        }

        // This parameter set invokes a single graphql operation:
        // target.
        internal void ProcessRecord_Target()
        {
            this._logger.name += " -Target";
            // Create new graphql operation target
            InitQueryTarget();
        }

        // This parameter set invokes a single graphql operation:
        // targetMapping.
        internal void ProcessRecord_TargetMapping()
        {
            this._logger.name += " -TargetMapping";
            // Create new graphql operation targetMapping
            InitQueryTargetMapping();
        }

        // This parameter set invokes a single graphql operation:
        // allTargetMappings.
        internal void ProcessRecord_TargetMappings()
        {
            this._logger.name += " -TargetMappings";
            // Create new graphql operation allTargetMappings
            InitQueryAllTargetMappings();
        }

        // This parameter set invokes a single graphql operation:
        // targets.
        internal void ProcessRecord_Targets()
        {
            this._logger.name += " -Targets";
            // Create new graphql operation targets
            InitQueryTargets();
        }


        // Create new GraphQL Query:
        // allArchivalPerObjectInfo(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: ArchivalPerObjectInfoSortByField
        //     filter: [ArchivalPerObjectInfoFilterInput!]
        //     activeOnly: Boolean! = true
        //     useCase: ArchivalEntityUseCaseType!
        //   ): ArchivalObjectInfoConnection!
        internal void InitQueryAllArchivalPerObjectInfo()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "ArchivalPerObjectInfoSortByField"),
                Tuple.Create("filter", "[ArchivalPerObjectInfoFilterInput!]"),
                Tuple.Create("activeOnly", "Boolean!"),
                Tuple.Create("useCase", "ArchivalEntityUseCaseType!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllArchivalPerObjectInfo",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: ArchivalPerObjectInfoSortByField,$filter: [ArchivalPerObjectInfoFilterInput!],$activeOnly: Boolean!,$useCase: ArchivalEntityUseCaseType!)",
                "ArchivalObjectInfoConnection",
                Query.AllArchivalPerObjectInfo,
                Query.AllArchivalPerObjectInfoFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someArchivalPerObjectInfoSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoSortByField]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	@{
		# OPTIONAL
		field = $someArchivalPerObjectInfoFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoFilterField]) for enum values.
		# OPTIONAL
		values = @(
			$someString
		)
}
)
# REQUIRED
$query.Var.activeOnly = $someBoolean
# REQUIRED
$query.Var.useCase = $someArchivalEntityUseCaseType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityUseCaseType]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // archivalBandwidthStats(input: ArchivalBandwidthStatsInput!): ArchivalBandwidthStatsReply!
        internal void InitQueryArchivalBandwidthStats()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ArchivalBandwidthStatsInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalBandwidthStats",
                "($input: ArchivalBandwidthStatsInput!)",
                "ArchivalBandwidthStatsReply",
                Query.ArchivalBandwidthStats,
                Query.ArchivalBandwidthStatsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	bandwidthType = $someArchivalBandwidthStatsRequestType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalBandwidthStatsRequestType]) for enum values.
	# REQUIRED
	clusterUuid = $someString
	# OPTIONAL
	dataLocationId = $someString
	# OPTIONAL
	range = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // cnpArchivalGroupsEncryptionDetails(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     nameSearchPrefix: String
        //     cloudTypeFilter: [TargetType!]
        //     sortBy: QueryArchivalLocationsEncryptionDetailsSortByField
        //     sortOrder: SortOrder
        //   ): CnpArchivalGroupEncryptionDetailsConnection!
        internal void InitQueryCnpArchivalGroupsEncryptionDetails()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("nameSearchPrefix", "String"),
                Tuple.Create("cloudTypeFilter", "[TargetType!]"),
                Tuple.Create("sortBy", "QueryArchivalLocationsEncryptionDetailsSortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCnpArchivalGroupsEncryptionDetails",
                "($first: Int,$after: String,$last: Int,$before: String,$nameSearchPrefix: String,$cloudTypeFilter: [TargetType!],$sortBy: QueryArchivalLocationsEncryptionDetailsSortByField,$sortOrder: SortOrder)",
                "CnpArchivalGroupEncryptionDetailsConnection",
                Query.CnpArchivalGroupsEncryptionDetails,
                Query.CnpArchivalGroupsEncryptionDetailsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.nameSearchPrefix = $someString
# OPTIONAL
$query.Var.cloudTypeFilter = @(
	$someTargetType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetType]) for enum values.
)
# OPTIONAL
$query.Var.sortBy = $someQueryArchivalLocationsEncryptionDetailsSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.QueryArchivalLocationsEncryptionDetailsSortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // archivalEntities(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     filter: [ArchivalEntityFilterInput!]
        //     sortBy: ArchivalEntityQuerySortByField
        //     sortOrder: SortOrder
        //   ): ArchivalEntityConnection!
        internal void InitQueryArchivalEntities()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("filter", "[ArchivalEntityFilterInput!]"),
                Tuple.Create("sortBy", "ArchivalEntityQuerySortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalEntities",
                "($first: Int,$after: String,$last: Int,$before: String,$filter: [ArchivalEntityFilterInput!],$sortBy: ArchivalEntityQuerySortByField,$sortOrder: SortOrder)",
                "ArchivalEntityConnection",
                Query.ArchivalEntities,
                Query.ArchivalEntitiesFieldSpec,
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
		# OPTIONAL
		field = $someArchivalEntityQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityQueryFilterField]) for enum values.
		# OPTIONAL
		textList = @(
			$someString
		)
}
)
# OPTIONAL
$query.Var.sortBy = $someArchivalEntityQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalEntityQuerySortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // failoverGroupArchivalLocations(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     failoverGroupId: UUID!
        //     filter: FailoverGroupArchivalLocationFilter
        //   ): FailoverGroupArchivalLocationConnection!
        internal void InitQueryFailoverGroupArchivalLocations()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("failoverGroupId", "UUID!"),
                Tuple.Create("filter", "FailoverGroupArchivalLocationFilter"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryFailoverGroupArchivalLocations",
                "($first: Int,$after: String,$last: Int,$before: String,$failoverGroupId: UUID!,$filter: FailoverGroupArchivalLocationFilter)",
                "FailoverGroupArchivalLocationConnection",
                Query.FailoverGroupArchivalLocations,
                Query.FailoverGroupArchivalLocationsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.failoverGroupId = $someString
# OPTIONAL
$query.Var.filter = @{
	# OPTIONAL
	sourceLocationName = @(
		$someString
	)
	# OPTIONAL
	targetLocationName = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Query:
        // featurePermissionForDataCenterRoleBasedArchival(permissionsGroups: [PermissionsGroup!]! = []): FeaturePermission!
        internal void InitQueryFeaturePermissionForDataCenterRoleBasedArchival()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("permissionsGroups", "[PermissionsGroup!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryFeaturePermissionForDataCenterRoleBasedArchival",
                "($permissionsGroups: [PermissionsGroup!]!)",
                "FeaturePermission",
                Query.FeaturePermissionForDataCenterRoleBasedArchival,
                Query.FeaturePermissionForDataCenterRoleBasedArchivalFieldSpec,
                @"# REQUIRED
$query.Var.permissionsGroups = @(
	$somePermissionsGroup # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PermissionsGroup]) for enum values.
)"
            );
        }

        // Create new GraphQL Query:
        // hierarchyObjectRecoveryTarget(fid: UUID!): HierarchyObject!
        internal void InitQueryHierarchyObjectRecoveryTarget()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("fid", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryHierarchyObjectRecoveryTarget",
                "($fid: UUID!)",
                "HierarchyObject",
                Query.HierarchyObjectRecoveryTarget,
                Query.HierarchyObjectRecoveryTargetFieldSpec,
                @"# REQUIRED
$query.Var.fid = $someString"
            );
        }

        // Create new GraphQL Query:
        // isTotpMandatoryInTargetVersion(version: String!): Boolean!
        internal void InitQueryIsTotpMandatoryInTargetVersion()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("version", "String!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryIsTotpMandatoryInTargetVersion",
                "($version: String!)",
                "System.Boolean",
                Query.IsTotpMandatoryInTargetVersion,
                Query.IsTotpMandatoryInTargetVersionFieldSpec,
                @"# REQUIRED
$query.Var.version = $someString"
            );
        }

        // Create new GraphQL Query:
        // archivalLocationEncryptionDetails(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     nameSearchPrefix: String
        //     sortBy: QueryArchivalLocationsEncryptionDetailsSortByField
        //     archivalLocationRekeyStatusFilterArg: [ArchivalLocationEncryptionJobStatus!]! = []
        //     archivalLocationRotationStatusFilterArg: [ArchivalLocationEncryptionJobStatus!]! = []
        //     archivalLocationKeyTypeFilterArg: [ArchivalLocationEncryptionKeyType!]! = []
        //     archivalLocationEncryptionStatusFilterArg: [ArchivalLocationEncryptionStatusFilter!]! = []
        //   ): ArchivalLocationEncryptionDetailsConnection!
        internal void InitQueryArchivalLocationEncryptionDetails()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("nameSearchPrefix", "String"),
                Tuple.Create("sortBy", "QueryArchivalLocationsEncryptionDetailsSortByField"),
                Tuple.Create("archivalLocationRekeyStatusFilterArg", "[ArchivalLocationEncryptionJobStatus!]!"),
                Tuple.Create("archivalLocationRotationStatusFilterArg", "[ArchivalLocationEncryptionJobStatus!]!"),
                Tuple.Create("archivalLocationKeyTypeFilterArg", "[ArchivalLocationEncryptionKeyType!]!"),
                Tuple.Create("archivalLocationEncryptionStatusFilterArg", "[ArchivalLocationEncryptionStatusFilter!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalLocationEncryptionDetails",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$nameSearchPrefix: String,$sortBy: QueryArchivalLocationsEncryptionDetailsSortByField,$archivalLocationRekeyStatusFilterArg: [ArchivalLocationEncryptionJobStatus!]!,$archivalLocationRotationStatusFilterArg: [ArchivalLocationEncryptionJobStatus!]!,$archivalLocationKeyTypeFilterArg: [ArchivalLocationEncryptionKeyType!]!,$archivalLocationEncryptionStatusFilterArg: [ArchivalLocationEncryptionStatusFilter!]!)",
                "ArchivalLocationEncryptionDetailsConnection",
                Query.ArchivalLocationEncryptionDetails,
                Query.ArchivalLocationEncryptionDetailsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.nameSearchPrefix = $someString
# OPTIONAL
$query.Var.sortBy = $someQueryArchivalLocationsEncryptionDetailsSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.QueryArchivalLocationsEncryptionDetailsSortByField]) for enum values.
# REQUIRED
$query.Var.archivalLocationRekeyStatusFilterArg = @(
	$someArchivalLocationEncryptionJobStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionJobStatus]) for enum values.
)
# REQUIRED
$query.Var.archivalLocationRotationStatusFilterArg = @(
	$someArchivalLocationEncryptionJobStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionJobStatus]) for enum values.
)
# REQUIRED
$query.Var.archivalLocationKeyTypeFilterArg = @(
	$someArchivalLocationEncryptionKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionKeyType]) for enum values.
)
# REQUIRED
$query.Var.archivalLocationEncryptionStatusFilterArg = @(
	$someArchivalLocationEncryptionStatusFilter # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationEncryptionStatusFilter]) for enum values.
)"
            );
        }

        // Create new GraphQL Query:
        // archivalLocationForecastRefreshStatus: ArchivalLocationForecastRefreshStatus!
        internal void InitQueryArchivalLocationForecastRefreshStatus()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalLocationForecastRefreshStatus",
                "",
                "ArchivalLocationForecastRefreshStatus",
                Query.ArchivalLocationForecastRefreshStatus,
                Query.ArchivalLocationForecastRefreshStatusFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // allArchivalLocationForecasts(locationIds: [UUID!]!): [ArchivalLocationForecast!]!
        internal void InitQueryAllArchivalLocationForecasts()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("locationIds", "[UUID!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllArchivalLocationForecasts",
                "($locationIds: [UUID!]!)",
                "List<ArchivalLocationForecast>",
                Query.AllArchivalLocationForecasts,
                Query.AllArchivalLocationForecastsFieldSpec,
                @"# REQUIRED
$query.Var.locationIds = @(
	$someString
)"
            );
        }

        // Create new GraphQL Query:
        // allLocationArchivalLag(input: GetLocationArchivalLagReq!): [ArchivalLag!]!
        internal void InitQueryAllLocationArchivalLag()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetLocationArchivalLagReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllLocationArchivalLag",
                "($input: GetLocationArchivalLagReq!)",
                "List<ArchivalLag>",
                Query.AllLocationArchivalLag,
                Query.AllLocationArchivalLagFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	locationId = $someString
	# OPTIONAL
	lookBackWindow = $someLookBackWindow # Call [Enum]::GetValues([RubrikSecurityCloud.Types.LookBackWindow]) for enum values.
}"
            );
        }

        // Create new GraphQL Query:
        // archivalLocationsForFailoverGroup(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     primaryClusterId: UUID!
        //     secondaryClusterId: UUID!
        //     filter: ArchivalLocationsForFailoverGroupFilter
        //   ): ArchivalLocationForFailoverGroupConnection!
        internal void InitQueryArchivalLocationsForFailoverGroup()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("primaryClusterId", "UUID!"),
                Tuple.Create("secondaryClusterId", "UUID!"),
                Tuple.Create("filter", "ArchivalLocationsForFailoverGroupFilter"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalLocationsForFailoverGroup",
                "($first: Int,$after: String,$last: Int,$before: String,$primaryClusterId: UUID!,$secondaryClusterId: UUID!,$filter: ArchivalLocationsForFailoverGroupFilter)",
                "ArchivalLocationForFailoverGroupConnection",
                Query.ArchivalLocationsForFailoverGroup,
                Query.ArchivalLocationsForFailoverGroupFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# REQUIRED
$query.Var.primaryClusterId = $someString
# REQUIRED
$query.Var.secondaryClusterId = $someString
# OPTIONAL
$query.Var.filter = @{
	# OPTIONAL
	locationType = @(
		$someTargetType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetType]) for enum values.
	)
	# OPTIONAL
	locationStatus = @(
		$someArchivalLocationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationStatus]) for enum values.
	)
}"
            );
        }

        // Create new GraphQL Query:
        // archivalMigration(sourceLocationId: UUID!): ArchivalMigrationInfo!
        internal void InitQueryArchivalMigration()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("sourceLocationId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalMigration",
                "($sourceLocationId: UUID!)",
                "ArchivalMigrationInfo",
                Query.ArchivalMigration,
                Query.ArchivalMigrationFieldSpec,
                @"# REQUIRED
$query.Var.sourceLocationId = $someString"
            );
        }

        // Create new GraphQL Query:
        // oktaCrossTenantTargetValidation(
        //     destinationOrgId: UUID!
        //     snapshotId: UUID!
        //     isWorkflowsRecovery: Boolean
        //     recoveryType: OktaCrossTenantRecoveryType
        //   ): ValidateOktaCrossTenantTargetReply!
        internal void InitQueryOktaCrossTenantTargetValidation()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("destinationOrgId", "UUID!"),
                Tuple.Create("snapshotId", "UUID!"),
                Tuple.Create("isWorkflowsRecovery", "Boolean"),
                Tuple.Create("recoveryType", "OktaCrossTenantRecoveryType"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryOktaCrossTenantTargetValidation",
                "($destinationOrgId: UUID!,$snapshotId: UUID!,$isWorkflowsRecovery: Boolean,$recoveryType: OktaCrossTenantRecoveryType)",
                "ValidateOktaCrossTenantTargetReply",
                Query.OktaCrossTenantTargetValidation,
                Query.OktaCrossTenantTargetValidationFieldSpec,
                @"# REQUIRED
$query.Var.destinationOrgId = $someString
# REQUIRED
$query.Var.snapshotId = $someString
# OPTIONAL
$query.Var.isWorkflowsRecovery = $someBoolean
# OPTIONAL
$query.Var.recoveryType = $someOktaCrossTenantRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.OktaCrossTenantRecoveryType]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // archivalPerObjectInfo(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: ArchivalPerObjectInfoSortByField
        //     filter: [ArchivalPerObjectInfoFilterInput!]
        //     input: UUID!
        //   ): ArchivalObjectInfoConnection!
        internal void InitQueryArchivalPerObjectInfo()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "ArchivalPerObjectInfoSortByField"),
                Tuple.Create("filter", "[ArchivalPerObjectInfoFilterInput!]"),
                Tuple.Create("input", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalPerObjectInfo",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: ArchivalPerObjectInfoSortByField,$filter: [ArchivalPerObjectInfoFilterInput!],$input: UUID!)",
                "ArchivalObjectInfoConnection",
                Query.ArchivalPerObjectInfo,
                Query.ArchivalPerObjectInfoFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someArchivalPerObjectInfoSortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoSortByField]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	@{
		# OPTIONAL
		field = $someArchivalPerObjectInfoFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalPerObjectInfoFilterField]) for enum values.
		# OPTIONAL
		values = @(
			$someString
		)
}
)
# REQUIRED
$query.Var.input = $someString"
            );
        }

        // Create new GraphQL Query:
        // rcsArchivalLocationsConsumptionStats(rcsAzureTargetConsumptionStatsRequest: RcsConsumptionStatsInput!): RcsAzureArchivalLocationsConsumptionStatsOutput!
        internal void InitQueryRcsArchivalLocationsConsumptionStats()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("rcsAzureTargetConsumptionStatsRequest", "RcsConsumptionStatsInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryRcsArchivalLocationsConsumptionStats",
                "($rcsAzureTargetConsumptionStatsRequest: RcsConsumptionStatsInput!)",
                "RcsAzureArchivalLocationsConsumptionStatsOutput",
                Query.RcsArchivalLocationsConsumptionStats,
                Query.RcsArchivalLocationsConsumptionStatsFieldSpec,
                @"# REQUIRED
$query.Var.rcsAzureTargetConsumptionStatsRequest = @{
	# REQUIRED
	locationIds = @(
		$someString
	)
	# REQUIRED
	metricName = $someRcsConsumptionMetricNameType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RcsConsumptionMetricNameType]) for enum values.
	# OPTIONAL
	doForecasting = $someBoolean
	# OPTIONAL
	retrieveConsumptionHistory = $someBoolean
}"
            );
        }

        // Create new GraphQL Query:
        // archivalReaderInfo(input: GetArchivalReaderInfoReq!): GetArchivalReaderInfoResp!
        internal void InitQueryArchivalReaderInfo()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetArchivalReaderInfoReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalReaderInfo",
                "($input: GetArchivalReaderInfoReq!)",
                "GetArchivalReaderInfoResp",
                Query.ArchivalReaderInfo,
                Query.ArchivalReaderInfoFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // archivalStorageUsage(input: UUID!, lookBackWindow: LookBackWindow): [ArchivalStorageUsage!]!
        internal void InitQueryArchivalStorageUsage()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "UUID!"),
                Tuple.Create("lookBackWindow", "LookBackWindow"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryArchivalStorageUsage",
                "($input: UUID!,$lookBackWindow: LookBackWindow)",
                "List<ArchivalStorageUsage>",
                Query.ArchivalStorageUsage,
                Query.ArchivalStorageUsageFieldSpec,
                @"# REQUIRED
$query.Var.input = $someString
# OPTIONAL
$query.Var.lookBackWindow = $someLookBackWindow # Call [Enum]::GetValues([RubrikSecurityCloud.Types.LookBackWindow]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // target(input: UUID!): Target!
        internal void InitQueryTarget()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryTarget",
                "($input: UUID!)",
                "Target",
                Query.Target,
                Query.TargetFieldSpec,
                @"# REQUIRED
$query.Var.input = $someString"
            );
        }

        // Create new GraphQL Query:
        // targetMapping(targetMappingId: UUID!): TargetMapping!
        internal void InitQueryTargetMapping()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("targetMappingId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryTargetMapping",
                "($targetMappingId: UUID!)",
                "TargetMapping",
                Query.TargetMapping,
                Query.TargetMappingFieldSpec,
                @"# REQUIRED
$query.Var.targetMappingId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allTargetMappings(
        //     sortBy: ArchivalGroupQuerySortByField
        //     sortOrder: SortOrder
        //     filter: [TargetMappingFilterInput!]
        //     contextFilter: ContextFilterTypeEnum
        //     isRcsStatsRequired: Boolean
        //   ): [TargetMapping!]!
        internal void InitQueryAllTargetMappings()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("sortBy", "ArchivalGroupQuerySortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("filter", "[TargetMappingFilterInput!]"),
                Tuple.Create("contextFilter", "ContextFilterTypeEnum"),
                Tuple.Create("isRcsStatsRequired", "Boolean"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllTargetMappings",
                "($sortBy: ArchivalGroupQuerySortByField,$sortOrder: SortOrder,$filter: [TargetMappingFilterInput!],$contextFilter: ContextFilterTypeEnum,$isRcsStatsRequired: Boolean)",
                "List<TargetMapping>",
                Query.AllTargetMappings,
                Query.AllTargetMappingsFieldSpec,
                @"# OPTIONAL
$query.Var.sortBy = $someArchivalGroupQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalGroupQuerySortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	@{
		# OPTIONAL
		field = $someTargetMappingQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetMappingQueryFilterField]) for enum values.
		# OPTIONAL
		text = $someString
		# OPTIONAL
		textList = @(
			$someString
		)
}
)
# OPTIONAL
$query.Var.contextFilter = $someContextFilterTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ContextFilterTypeEnum]) for enum values.
# OPTIONAL
$query.Var.isRcsStatsRequired = $someBoolean"
            );
        }

        // Create new GraphQL Query:
        // targets(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortBy: ArchivalLocationQuerySortByField
        //     sortOrder: SortOrder
        //     filter: [TargetFilterInput!]
        //     contextFilter: ContextFilterTypeEnum
        //   ): TargetConnection!
        internal void InitQueryTargets()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortBy", "ArchivalLocationQuerySortByField"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("filter", "[TargetFilterInput!]"),
                Tuple.Create("contextFilter", "ContextFilterTypeEnum"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryTargets",
                "($first: Int,$after: String,$last: Int,$before: String,$sortBy: ArchivalLocationQuerySortByField,$sortOrder: SortOrder,$filter: [TargetFilterInput!],$contextFilter: ContextFilterTypeEnum)",
                "TargetConnection",
                Query.Targets,
                Query.TargetsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortBy = $someArchivalLocationQuerySortByField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ArchivalLocationQuerySortByField]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.filter = @(
	@{
		# OPTIONAL
		field = $someTargetQueryFilterField # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TargetQueryFilterField]) for enum values.
		# OPTIONAL
		text = $someString
		# OPTIONAL
		textList = @(
			$someString
		)
}
)
# OPTIONAL
$query.Var.contextFilter = $someContextFilterTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ContextFilterTypeEnum]) for enum values."
            );
        }


    } // class New_RscQueryArchival
}