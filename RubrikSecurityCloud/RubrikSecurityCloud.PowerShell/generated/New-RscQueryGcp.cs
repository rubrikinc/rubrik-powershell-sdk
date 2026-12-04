// New-RscQueryGcp.cs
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
    /// Create a new RscQuery object for any of the 31
    /// operations in the 'Google Cloud Platform' API domain:
    /// BigQueryDataset, BigQueryDatasetPointInTimeRecoveryWindow, BigQueryDatasets, CloudAccountGetProject, CloudAccountGrantedPermissionsGroups, CloudAccountMissingPermissionsForAddition, CloudAccountProjectsByFeature, CloudAccountProjectsForOauth, CloudSqlInstance, CloudSqlInstances, ExocomputeConfigs, ExocomputePrivateContainerRegistry, FeaturePermissionsForCloudAccount, GetDefaultCredentialsServiceAccount, GetResourceSetupTemplate, LatestPermissionsByPermissionsGroup, ListAllProjectsForOauth, NativeBuckets, NativeCloudSqlInstanceTiers, NativeCompatibleMachineTypes, NativeNetworks, NativeNetworksByCloudAccountId, NativeProjectsWithAccessibleNetworks, NativeRegions, NativeStoredMachineTypes, NativeStoredMachineTypesInProject, NativeStoredNetworkNames, NativeStoredNetworkNamesInProject, NativeStoredRegions, NativeStoredRegionsInProject, or ValidatePcrServiceAccount.
    /// </summary>
    /// <description>
    /// New-RscQueryGcp creates a new
    /// query object for operations
    /// in the 'Google Cloud Platform' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 31 operations
    /// in the 'Google Cloud Platform' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: BigQueryDataset, BigQueryDatasetPointInTimeRecoveryWindow, BigQueryDatasets, CloudAccountGetProject, CloudAccountGrantedPermissionsGroups, CloudAccountMissingPermissionsForAddition, CloudAccountProjectsByFeature, CloudAccountProjectsForOauth, CloudSqlInstance, CloudSqlInstances, ExocomputeConfigs, ExocomputePrivateContainerRegistry, FeaturePermissionsForCloudAccount, GetDefaultCredentialsServiceAccount, GetResourceSetupTemplate, LatestPermissionsByPermissionsGroup, ListAllProjectsForOauth, NativeBuckets, NativeCloudSqlInstanceTiers, NativeCompatibleMachineTypes, NativeNetworks, NativeNetworksByCloudAccountId, NativeProjectsWithAccessibleNetworks, NativeRegions, NativeStoredMachineTypes, NativeStoredMachineTypesInProject, NativeStoredNetworkNames, NativeStoredNetworkNamesInProject, NativeStoredRegions, NativeStoredRegionsInProject, or ValidatePcrServiceAccount.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryGcp -BigQueryDataset).Info().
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
    /// (New-RscQueryGcp -BigQueryDataset).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the BigQueryDataset operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: BigQueryDataset
    /// 
    /// $query = New-RscQueryGcp -Operation BigQueryDataset
    /// 
    /// # REQUIRED
    /// $query.Var.gcpBigQueryDatasetRubrikId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpBigQueryDataset
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the BigQueryDatasetPointInTimeRecoveryWindow operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: BigQueryDatasetPointInTimeRecoveryWindow
    /// 
    /// $query = New-RscQueryGcp -Operation BigQueryDatasetPointInTimeRecoveryWindow
    /// 
    /// # REQUIRED
    /// $query.Var.bigQueryDatasetRubrikId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpBigQueryDatasetPointInTimeRecoveryWindow
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the BigQueryDatasets operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: BigQueryDatasets
    /// 
    /// $query = New-RscQueryGcp -Operation BigQueryDatasets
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
    /// $query.Var.sortBy = $someGcpBigQueryDatasetSortFields # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpBigQueryDatasetSortFields]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.bigQueryDatasetFilters = @{
    /// 	# OPTIONAL
    /// 	nameOrIdSubstringFilter = @{
    /// 		# REQUIRED
    /// 		nameOrIdSubstring = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	effectiveSlaFilter = @{
    /// 		# REQUIRED
    /// 		effectiveSlaIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	projectFilter = @{
    /// 		# REQUIRED
    /// 		projectIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	labelFilter = @{
    /// 		# REQUIRED
    /// 		labelFilterParams = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				filterType = $someGcpNativeLabelFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpNativeLabelFilterType]) for enum values.
    /// 				# REQUIRED
    /// 				labelKey = $someString
    /// 				# REQUIRED
    /// 				labelValue = $someString
    /// 			}
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	regionFilter = @{
    /// 		# REQUIRED
    /// 		regions = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	relicFilter = @{
    /// 		# REQUIRED
    /// 		relic = $someBoolean
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpBigQueryDatasetConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudAccountGetProject operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudAccountGetProject
    /// 
    /// $query = New-RscQueryGcp -Operation CloudAccountGetProject
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	projectId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpCloudAccountGetProjectResponse
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudAccountGrantedPermissionsGroups operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudAccountGrantedPermissionsGroups
    /// 
    /// $query = New-RscQueryGcp -Operation CloudAccountGrantedPermissionsGroups
    /// 
    /// # REQUIRED
    /// $query.Var.cloudAccountId = $someString
    /// # OPTIONAL
    /// $query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;CloudAccountFeaturePermission&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudAccountMissingPermissionsForAddition operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudAccountMissingPermissionsForAddition
    /// 
    /// $query = New-RscQueryGcp -Operation CloudAccountMissingPermissionsForAddition
    /// 
    /// # REQUIRED
    /// $query.Var.sessionId = $someString
    /// # REQUIRED
    /// $query.Var.projectIds = @(
    /// 	$someString
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpCloudAccountMissingPermissionsForAddition&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudAccountProjectsByFeature operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudAccountProjectsByFeature
    /// 
    /// $query = New-RscQueryGcp -Operation CloudAccountProjectsByFeature
    /// 
    /// # OPTIONAL
    /// $query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// # OPTIONAL
    /// $query.Var.features = @(
    /// 	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.projectStatusFilters = @(
    /// 	$someCloudAccountStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountStatus]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.projectSearchText = $someString
    /// # OPTIONAL
    /// $query.Var.aggregateFeatures = $someBoolean
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpCloudAccountProjectDetail&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudAccountProjectsForOauth operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudAccountProjectsForOauth
    /// 
    /// $query = New-RscQueryGcp -Operation CloudAccountProjectsForOauth
    /// 
    /// # REQUIRED
    /// $query.Var.sessionId = $someString
    /// # REQUIRED
    /// $query.Var.features = @(
    /// 	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// )
    /// # REQUIRED
    /// $query.Var.checkPermissions = $someBoolean
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpCloudAccountProjectForOauth&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudSqlInstance operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudSqlInstance
    /// 
    /// $query = New-RscQueryGcp -Operation CloudSqlInstance
    /// 
    /// # REQUIRED
    /// $query.Var.gcpCloudSqlInstanceRubrikId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpCloudSqlInstance
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CloudSqlInstances operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: CloudSqlInstances
    /// 
    /// $query = New-RscQueryGcp -Operation CloudSqlInstances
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
    /// $query.Var.sortBy = $someGcpCloudSqlInstanceSortFields # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlInstanceSortFields]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.cloudSqlInstanceFilters = @{
    /// 	# OPTIONAL
    /// 	nameOrIdSubstringFilter = @{
    /// 		# REQUIRED
    /// 		nameOrIdSubstring = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	effectiveSlaFilter = @{
    /// 		# REQUIRED
    /// 		effectiveSlaIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	projectFilter = @{
    /// 		# REQUIRED
    /// 		projectIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	regionFilter = @{
    /// 		# REQUIRED
    /// 		regions = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	labelFilter = @{
    /// 		# REQUIRED
    /// 		labelFilterParams = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				filterType = $someGcpNativeLabelFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpNativeLabelFilterType]) for enum values.
    /// 				# REQUIRED
    /// 				labelKey = $someString
    /// 				# REQUIRED
    /// 				labelValue = $someString
    /// 			}
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	engineTypeFilter = @{
    /// 		# REQUIRED
    /// 		engineTypes = @(
    /// 			$someGcpCloudSqlEngineType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEngineType]) for enum values.
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	relicFilter = @{
    /// 		# REQUIRED
    /// 		relic = $someBoolean
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpCloudSqlInstanceConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ExocomputeConfigs operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: ExocomputeConfigs
    /// 
    /// $query = New-RscQueryGcp -Operation ExocomputeConfigs
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	accountId = $someString
    /// 	# REQUIRED
    /// 	cloudAccountId = $someString
    /// 	# OPTIONAL
    /// 	regions = @(
    /// 		$someGcpCloudAccountRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudAccountRegion]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	showHealthCheckStatus = $someBoolean
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpGetExocomputeConfigsReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ExocomputePrivateContainerRegistry operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: ExocomputePrivateContainerRegistry
    /// 
    /// $query = New-RscQueryGcp -Operation ExocomputePrivateContainerRegistry
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GetGcpExocomputePrivateContainerRegistryReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the FeaturePermissionsForCloudAccount operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: FeaturePermissionsForCloudAccount
    /// 
    /// $query = New-RscQueryGcp -Operation FeaturePermissionsForCloudAccount
    /// 
    /// # REQUIRED
    /// $query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpPermission&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GetDefaultCredentialsServiceAccount operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: GetDefaultCredentialsServiceAccount
    /// 
    /// $query = New-RscQueryGcp -Operation GetDefaultCredentialsServiceAccount
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: System.String
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GetResourceSetupTemplate operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: GetResourceSetupTemplate
    /// 
    /// $query = New-RscQueryGcp -Operation GetResourceSetupTemplate
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	projectsWithFeatures = @(
    /// 		@{
    /// 			# OPTIONAL
    /// 			projectNativeId = $someString
    /// 			# OPTIONAL
    /// 			featuresWithPermissionGroups = @(
    /// 				@{
    /// 					# OPTIONAL
    /// 					featureType = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// 					# OPTIONAL
    /// 					permissionsGroups = @(
    /// 						$somePermissionsGroup # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PermissionsGroup]) for enum values.
    /// 					)
    /// 					# OPTIONAL
    /// 					tagBindings = @(
    /// 						@{
    /// 							# OPTIONAL
    /// 							scopeId = $someString
    /// 							# OPTIONAL
    /// 							conditions = @(
    /// 								@{
    /// 									# OPTIONAL
    /// 									keyPrefix = $someTagConditionKeyPrefix # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TagConditionKeyPrefix]) for enum values.
    /// 									# OPTIONAL
    /// 									key = $someString
    /// 									# OPTIONAL
    /// 									operator = $someTagConditionOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TagConditionOperator]) for enum values.
    /// 									# OPTIONAL
    /// 									values = @(
    /// 										$someString
    /// 									)
    /// 								}
    /// 							)
    /// 						}
    /// 					)
    /// 				}
    /// 			)
    /// 		}
    /// 	)
    /// 	# OPTIONAL
    /// 	pcrConfig = @{
    /// 		# REQUIRED
    /// 		registryUrl = $someString
    /// 		# REQUIRED
    /// 		projectNativeId = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	projectIdToServiceAccount = @{
    /// 		# REQUIRED
    /// 		projectIdToServiceAccountList = @(
    /// 			@{
    /// 				# OPTIONAL
    /// 				key = $someString
    /// 				# OPTIONAL
    /// 				value = $someString
    /// 			}
    /// 		)
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpGetResourceSetupTemplateReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the LatestPermissionsByPermissionsGroup operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: LatestPermissionsByPermissionsGroup
    /// 
    /// $query = New-RscQueryGcp -Operation LatestPermissionsByPermissionsGroup
    /// 
    /// # REQUIRED
    /// $query.Var.features = @(
    /// 	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// )
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpFeatureWithPermissionGroups&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ListAllProjectsForOauth operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: ListAllProjectsForOauth
    /// 
    /// $query = New-RscQueryGcp -Operation ListAllProjectsForOauth
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	sessionId = $someString
    /// 	# REQUIRED
    /// 	features = @(
    /// 		$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	filter = $someString
    /// 	# OPTIONAL
    /// 	shouldTruncate = $someBoolean
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GcpListAllProjectsForOauthReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeBuckets operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeBuckets
    /// 
    /// $query = New-RscQueryGcp -Operation NativeBuckets
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpNativeBucket&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeCloudSqlInstanceTiers operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeCloudSqlInstanceTiers
    /// 
    /// $query = New-RscQueryGcp -Operation NativeCloudSqlInstanceTiers
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// # REQUIRED
    /// $query.Var.region = $someGcpCloudAccountRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudAccountRegion]) for enum values.
    /// # REQUIRED
    /// $query.Var.edition = $someGcpCloudSqlEdition # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEdition]) for enum values.
    /// # REQUIRED
    /// $query.Var.engineType = $someGcpCloudSqlEngineType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEngineType]) for enum values.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeCompatibleMachineTypes operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeCompatibleMachineTypes
    /// 
    /// $query = New-RscQueryGcp -Operation NativeCompatibleMachineTypes
    /// 
    /// # REQUIRED
    /// $query.Var.targetZone = $someString
    /// # REQUIRED
    /// $query.Var.snapshotId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeNetworks operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeNetworks
    /// 
    /// $query = New-RscQueryGcp -Operation NativeNetworks
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpNativeNetwork&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeNetworksByCloudAccountId operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeNetworksByCloudAccountId
    /// 
    /// $query = New-RscQueryGcp -Operation NativeNetworksByCloudAccountId
    /// 
    /// # REQUIRED
    /// $query.Var.cloudAccountId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpNetwork&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeProjectsWithAccessibleNetworks operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeProjectsWithAccessibleNetworks
    /// 
    /// $query = New-RscQueryGcp -Operation NativeProjectsWithAccessibleNetworks
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;NetworkHostProject&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeRegions operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeRegions
    /// 
    /// $query = New-RscQueryGcp -Operation NativeRegions
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;GcpNativeRegion&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredMachineTypes operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredMachineTypes
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredMachineTypes
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredMachineTypesInProject operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredMachineTypesInProject
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredMachineTypesInProject
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredNetworkNames operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredNetworkNames
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredNetworkNames
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredNetworkNamesInProject operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredNetworkNamesInProject
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredNetworkNamesInProject
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredRegions operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredRegions
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredRegions
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the NativeStoredRegionsInProject operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: NativeStoredRegionsInProject
    /// 
    /// $query = New-RscQueryGcp -Operation NativeStoredRegionsInProject
    /// 
    /// # REQUIRED
    /// $query.Var.projectId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: List&lt;System.String&gt;
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ValidatePcrServiceAccount operation
    /// of the 'Google Cloud Platform' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Gcp
    /// # API Operation: ValidatePcrServiceAccount
    /// 
    /// $query = New-RscQueryGcp -Operation ValidatePcrServiceAccount
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	serviceAccountEmail = $someString
    /// 	# REQUIRED
    /// 	serviceAccountOwnershipToken = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ValidateGcpPcrServiceAccountReply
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
        "RscQueryGcp",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscQueryGcp : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "BigQueryDataset",
                "BigQueryDatasetPointInTimeRecoveryWindow",
                "BigQueryDatasets",
                "CloudAccountGetProject",
                "CloudAccountGrantedPermissionsGroups",
                "CloudAccountMissingPermissionsForAddition",
                "CloudAccountProjectsByFeature",
                "CloudAccountProjectsForOauth",
                "CloudSqlInstance",
                "CloudSqlInstances",
                "ExocomputeConfigs",
                "ExocomputePrivateContainerRegistry",
                "FeaturePermissionsForCloudAccount",
                "GetDefaultCredentialsServiceAccount",
                "GetResourceSetupTemplate",
                "LatestPermissionsByPermissionsGroup",
                "ListAllProjectsForOauth",
                "NativeBuckets",
                "NativeCloudSqlInstanceTiers",
                "NativeCompatibleMachineTypes",
                "NativeNetworks",
                "NativeNetworksByCloudAccountId",
                "NativeProjectsWithAccessibleNetworks",
                "NativeRegions",
                "NativeStoredMachineTypes",
                "NativeStoredMachineTypesInProject",
                "NativeStoredNetworkNames",
                "NativeStoredNetworkNamesInProject",
                "NativeStoredRegions",
                "NativeStoredRegionsInProject",
                "ValidatePcrServiceAccount",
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
                    case "BigQueryDataset":
                        this.ProcessRecord_BigQueryDataset();
                        break;
                    case "BigQueryDatasetPointInTimeRecoveryWindow":
                        this.ProcessRecord_BigQueryDatasetPointInTimeRecoveryWindow();
                        break;
                    case "BigQueryDatasets":
                        this.ProcessRecord_BigQueryDatasets();
                        break;
                    case "CloudAccountGetProject":
                        this.ProcessRecord_CloudAccountGetProject();
                        break;
                    case "CloudAccountGrantedPermissionsGroups":
                        this.ProcessRecord_CloudAccountGrantedPermissionsGroups();
                        break;
                    case "CloudAccountMissingPermissionsForAddition":
                        this.ProcessRecord_CloudAccountMissingPermissionsForAddition();
                        break;
                    case "CloudAccountProjectsByFeature":
                        this.ProcessRecord_CloudAccountProjectsByFeature();
                        break;
                    case "CloudAccountProjectsForOauth":
                        this.ProcessRecord_CloudAccountProjectsForOauth();
                        break;
                    case "CloudSqlInstance":
                        this.ProcessRecord_CloudSqlInstance();
                        break;
                    case "CloudSqlInstances":
                        this.ProcessRecord_CloudSqlInstances();
                        break;
                    case "ExocomputeConfigs":
                        this.ProcessRecord_ExocomputeConfigs();
                        break;
                    case "ExocomputePrivateContainerRegistry":
                        this.ProcessRecord_ExocomputePrivateContainerRegistry();
                        break;
                    case "FeaturePermissionsForCloudAccount":
                        this.ProcessRecord_FeaturePermissionsForCloudAccount();
                        break;
                    case "GetDefaultCredentialsServiceAccount":
                        this.ProcessRecord_GetDefaultCredentialsServiceAccount();
                        break;
                    case "GetResourceSetupTemplate":
                        this.ProcessRecord_GetResourceSetupTemplate();
                        break;
                    case "LatestPermissionsByPermissionsGroup":
                        this.ProcessRecord_LatestPermissionsByPermissionsGroup();
                        break;
                    case "ListAllProjectsForOauth":
                        this.ProcessRecord_ListAllProjectsForOauth();
                        break;
                    case "NativeBuckets":
                        this.ProcessRecord_NativeBuckets();
                        break;
                    case "NativeCloudSqlInstanceTiers":
                        this.ProcessRecord_NativeCloudSqlInstanceTiers();
                        break;
                    case "NativeCompatibleMachineTypes":
                        this.ProcessRecord_NativeCompatibleMachineTypes();
                        break;
                    case "NativeNetworks":
                        this.ProcessRecord_NativeNetworks();
                        break;
                    case "NativeNetworksByCloudAccountId":
                        this.ProcessRecord_NativeNetworksByCloudAccountId();
                        break;
                    case "NativeProjectsWithAccessibleNetworks":
                        this.ProcessRecord_NativeProjectsWithAccessibleNetworks();
                        break;
                    case "NativeRegions":
                        this.ProcessRecord_NativeRegions();
                        break;
                    case "NativeStoredMachineTypes":
                        this.ProcessRecord_NativeStoredMachineTypes();
                        break;
                    case "NativeStoredMachineTypesInProject":
                        this.ProcessRecord_NativeStoredMachineTypesInProject();
                        break;
                    case "NativeStoredNetworkNames":
                        this.ProcessRecord_NativeStoredNetworkNames();
                        break;
                    case "NativeStoredNetworkNamesInProject":
                        this.ProcessRecord_NativeStoredNetworkNamesInProject();
                        break;
                    case "NativeStoredRegions":
                        this.ProcessRecord_NativeStoredRegions();
                        break;
                    case "NativeStoredRegionsInProject":
                        this.ProcessRecord_NativeStoredRegionsInProject();
                        break;
                    case "ValidatePcrServiceAccount":
                        this.ProcessRecord_ValidatePcrServiceAccount();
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
        // gcpBigQueryDataset.
        internal void ProcessRecord_BigQueryDataset()
        {
            this._logger.name += " -BigQueryDataset";
            // Create new graphql operation gcpBigQueryDataset
            InitQueryGcpBigQueryDataset();
        }

        // This parameter set invokes a single graphql operation:
        // gcpBigQueryDatasetPointInTimeRecoveryWindow.
        internal void ProcessRecord_BigQueryDatasetPointInTimeRecoveryWindow()
        {
            this._logger.name += " -BigQueryDatasetPointInTimeRecoveryWindow";
            // Create new graphql operation gcpBigQueryDatasetPointInTimeRecoveryWindow
            InitQueryGcpBigQueryDatasetPointInTimeRecoveryWindow();
        }

        // This parameter set invokes a single graphql operation:
        // gcpBigQueryDatasets.
        internal void ProcessRecord_BigQueryDatasets()
        {
            this._logger.name += " -BigQueryDatasets";
            // Create new graphql operation gcpBigQueryDatasets
            InitQueryGcpBigQueryDatasets();
        }

        // This parameter set invokes a single graphql operation:
        // gcpCloudAccountGetProject.
        internal void ProcessRecord_CloudAccountGetProject()
        {
            this._logger.name += " -CloudAccountGetProject";
            // Create new graphql operation gcpCloudAccountGetProject
            InitQueryGcpCloudAccountGetProject();
        }

        // This parameter set invokes a single graphql operation:
        // gcpCloudAccountGrantedPermissionsGroups.
        internal void ProcessRecord_CloudAccountGrantedPermissionsGroups()
        {
            this._logger.name += " -CloudAccountGrantedPermissionsGroups";
            // Create new graphql operation gcpCloudAccountGrantedPermissionsGroups
            InitQueryGcpCloudAccountGrantedPermissionsGroups();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpCloudAccountMissingPermissionsForAddition.
        internal void ProcessRecord_CloudAccountMissingPermissionsForAddition()
        {
            this._logger.name += " -CloudAccountMissingPermissionsForAddition";
            // Create new graphql operation allGcpCloudAccountMissingPermissionsForAddition
            InitQueryAllGcpCloudAccountMissingPermissionsForAddition();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpCloudAccountProjectsByFeature.
        internal void ProcessRecord_CloudAccountProjectsByFeature()
        {
            this._logger.name += " -CloudAccountProjectsByFeature";
            // Create new graphql operation allGcpCloudAccountProjectsByFeature
            InitQueryAllGcpCloudAccountProjectsByFeature();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpCloudAccountProjectsForOauth.
        internal void ProcessRecord_CloudAccountProjectsForOauth()
        {
            this._logger.name += " -CloudAccountProjectsForOauth";
            // Create new graphql operation allGcpCloudAccountProjectsForOauth
            InitQueryAllGcpCloudAccountProjectsForOauth();
        }

        // This parameter set invokes a single graphql operation:
        // gcpCloudSqlInstance.
        internal void ProcessRecord_CloudSqlInstance()
        {
            this._logger.name += " -CloudSqlInstance";
            // Create new graphql operation gcpCloudSqlInstance
            InitQueryGcpCloudSqlInstance();
        }

        // This parameter set invokes a single graphql operation:
        // gcpCloudSqlInstances.
        internal void ProcessRecord_CloudSqlInstances()
        {
            this._logger.name += " -CloudSqlInstances";
            // Create new graphql operation gcpCloudSqlInstances
            InitQueryGcpCloudSqlInstances();
        }

        // This parameter set invokes a single graphql operation:
        // gcpExocomputeConfigs.
        internal void ProcessRecord_ExocomputeConfigs()
        {
            this._logger.name += " -ExocomputeConfigs";
            // Create new graphql operation gcpExocomputeConfigs
            InitQueryGcpExocomputeConfigs();
        }

        // This parameter set invokes a single graphql operation:
        // gcpExocomputePrivateContainerRegistry.
        internal void ProcessRecord_ExocomputePrivateContainerRegistry()
        {
            this._logger.name += " -ExocomputePrivateContainerRegistry";
            // Create new graphql operation gcpExocomputePrivateContainerRegistry
            InitQueryGcpExocomputePrivateContainerRegistry();
        }

        // This parameter set invokes a single graphql operation:
        // allFeaturePermissionsForGcpCloudAccount.
        internal void ProcessRecord_FeaturePermissionsForCloudAccount()
        {
            this._logger.name += " -FeaturePermissionsForCloudAccount";
            // Create new graphql operation allFeaturePermissionsForGcpCloudAccount
            InitQueryAllFeaturePermissionsForGcpCloudAccount();
        }

        // This parameter set invokes a single graphql operation:
        // gcpGetDefaultCredentialsServiceAccount.
        internal void ProcessRecord_GetDefaultCredentialsServiceAccount()
        {
            this._logger.name += " -GetDefaultCredentialsServiceAccount";
            // Create new graphql operation gcpGetDefaultCredentialsServiceAccount
            InitQueryGcpGetDefaultCredentialsServiceAccount();
        }

        // This parameter set invokes a single graphql operation:
        // gcpGetResourceSetupTemplate.
        internal void ProcessRecord_GetResourceSetupTemplate()
        {
            this._logger.name += " -GetResourceSetupTemplate";
            // Create new graphql operation gcpGetResourceSetupTemplate
            InitQueryGcpGetResourceSetupTemplate();
        }

        // This parameter set invokes a single graphql operation:
        // allLatestPermissionsByPermissionsGroupGcp.
        internal void ProcessRecord_LatestPermissionsByPermissionsGroup()
        {
            this._logger.name += " -LatestPermissionsByPermissionsGroup";
            // Create new graphql operation allLatestPermissionsByPermissionsGroupGcp
            InitQueryAllLatestPermissionsByPermissionsGroupGcp();
        }

        // This parameter set invokes a single graphql operation:
        // gcpListAllProjectsForOauth.
        internal void ProcessRecord_ListAllProjectsForOauth()
        {
            this._logger.name += " -ListAllProjectsForOauth";
            // Create new graphql operation gcpListAllProjectsForOauth
            InitQueryGcpListAllProjectsForOauth();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeBuckets.
        internal void ProcessRecord_NativeBuckets()
        {
            this._logger.name += " -NativeBuckets";
            // Create new graphql operation allGcpNativeBuckets
            InitQueryAllGcpNativeBuckets();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeCloudSqlInstanceTiers.
        internal void ProcessRecord_NativeCloudSqlInstanceTiers()
        {
            this._logger.name += " -NativeCloudSqlInstanceTiers";
            // Create new graphql operation allGcpNativeCloudSqlInstanceTiers
            InitQueryAllGcpNativeCloudSqlInstanceTiers();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeCompatibleMachineTypes.
        internal void ProcessRecord_NativeCompatibleMachineTypes()
        {
            this._logger.name += " -NativeCompatibleMachineTypes";
            // Create new graphql operation allGcpNativeCompatibleMachineTypes
            InitQueryAllGcpNativeCompatibleMachineTypes();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeNetworks.
        internal void ProcessRecord_NativeNetworks()
        {
            this._logger.name += " -NativeNetworks";
            // Create new graphql operation allGcpNativeNetworks
            InitQueryAllGcpNativeNetworks();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeNetworksByCloudAccountId.
        internal void ProcessRecord_NativeNetworksByCloudAccountId()
        {
            this._logger.name += " -NativeNetworksByCloudAccountId";
            // Create new graphql operation allGcpNativeNetworksByCloudAccountId
            InitQueryAllGcpNativeNetworksByCloudAccountId();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeProjectsWithAccessibleNetworks.
        internal void ProcessRecord_NativeProjectsWithAccessibleNetworks()
        {
            this._logger.name += " -NativeProjectsWithAccessibleNetworks";
            // Create new graphql operation allGcpNativeProjectsWithAccessibleNetworks
            InitQueryAllGcpNativeProjectsWithAccessibleNetworks();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeRegions.
        internal void ProcessRecord_NativeRegions()
        {
            this._logger.name += " -NativeRegions";
            // Create new graphql operation allGcpNativeRegions
            InitQueryAllGcpNativeRegions();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredMachineTypes.
        internal void ProcessRecord_NativeStoredMachineTypes()
        {
            this._logger.name += " -NativeStoredMachineTypes";
            // Create new graphql operation allGcpNativeStoredMachineTypes
            InitQueryAllGcpNativeStoredMachineTypes();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredMachineTypesInProject.
        internal void ProcessRecord_NativeStoredMachineTypesInProject()
        {
            this._logger.name += " -NativeStoredMachineTypesInProject";
            // Create new graphql operation allGcpNativeStoredMachineTypesInProject
            InitQueryAllGcpNativeStoredMachineTypesInProject();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredNetworkNames.
        internal void ProcessRecord_NativeStoredNetworkNames()
        {
            this._logger.name += " -NativeStoredNetworkNames";
            // Create new graphql operation allGcpNativeStoredNetworkNames
            InitQueryAllGcpNativeStoredNetworkNames();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredNetworkNamesInProject.
        internal void ProcessRecord_NativeStoredNetworkNamesInProject()
        {
            this._logger.name += " -NativeStoredNetworkNamesInProject";
            // Create new graphql operation allGcpNativeStoredNetworkNamesInProject
            InitQueryAllGcpNativeStoredNetworkNamesInProject();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredRegions.
        internal void ProcessRecord_NativeStoredRegions()
        {
            this._logger.name += " -NativeStoredRegions";
            // Create new graphql operation allGcpNativeStoredRegions
            InitQueryAllGcpNativeStoredRegions();
        }

        // This parameter set invokes a single graphql operation:
        // allGcpNativeStoredRegionsInProject.
        internal void ProcessRecord_NativeStoredRegionsInProject()
        {
            this._logger.name += " -NativeStoredRegionsInProject";
            // Create new graphql operation allGcpNativeStoredRegionsInProject
            InitQueryAllGcpNativeStoredRegionsInProject();
        }

        // This parameter set invokes a single graphql operation:
        // validateGcpPcrServiceAccount.
        internal void ProcessRecord_ValidatePcrServiceAccount()
        {
            this._logger.name += " -ValidatePcrServiceAccount";
            // Create new graphql operation validateGcpPcrServiceAccount
            InitQueryValidateGcpPcrServiceAccount();
        }


        // Create new GraphQL Query:
        // gcpBigQueryDataset(gcpBigQueryDatasetRubrikId: UUID!): GcpBigQueryDataset!
        internal void InitQueryGcpBigQueryDataset()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("gcpBigQueryDatasetRubrikId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpBigQueryDataset",
                "($gcpBigQueryDatasetRubrikId: UUID!)",
                "GcpBigQueryDataset",
                Query.GcpBigQueryDataset,
                Query.GcpBigQueryDatasetFieldSpec,
                @"# REQUIRED
$query.Var.gcpBigQueryDatasetRubrikId = $someString"
            );
        }

        // Create new GraphQL Query:
        // gcpBigQueryDatasetPointInTimeRecoveryWindow(bigQueryDatasetRubrikId: UUID!): GcpBigQueryDatasetPointInTimeRecoveryWindow!
        internal void InitQueryGcpBigQueryDatasetPointInTimeRecoveryWindow()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("bigQueryDatasetRubrikId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpBigQueryDatasetPointInTimeRecoveryWindow",
                "($bigQueryDatasetRubrikId: UUID!)",
                "GcpBigQueryDatasetPointInTimeRecoveryWindow",
                Query.GcpBigQueryDatasetPointInTimeRecoveryWindow,
                Query.GcpBigQueryDatasetPointInTimeRecoveryWindowFieldSpec,
                @"# REQUIRED
$query.Var.bigQueryDatasetRubrikId = $someString"
            );
        }

        // Create new GraphQL Query:
        // gcpBigQueryDatasets(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortBy: GcpBigQueryDatasetSortFields
        //     sortOrder: SortOrder
        //     bigQueryDatasetFilters: GcpBigQueryDatasetFilters
        //   ): GcpBigQueryDatasetConnection!
        internal void InitQueryGcpBigQueryDatasets()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortBy", "GcpBigQueryDatasetSortFields"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("bigQueryDatasetFilters", "GcpBigQueryDatasetFilters"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpBigQueryDatasets",
                "($first: Int,$after: String,$last: Int,$before: String,$sortBy: GcpBigQueryDatasetSortFields,$sortOrder: SortOrder,$bigQueryDatasetFilters: GcpBigQueryDatasetFilters)",
                "GcpBigQueryDatasetConnection",
                Query.GcpBigQueryDatasets,
                Query.GcpBigQueryDatasetsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortBy = $someGcpBigQueryDatasetSortFields # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpBigQueryDatasetSortFields]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.bigQueryDatasetFilters = @{
	# OPTIONAL
	nameOrIdSubstringFilter = @{
		# REQUIRED
		nameOrIdSubstring = $someString
	}
	# OPTIONAL
	effectiveSlaFilter = @{
		# REQUIRED
		effectiveSlaIds = @(
			$someString
		)
	}
	# OPTIONAL
	projectFilter = @{
		# REQUIRED
		projectIds = @(
			$someString
		)
	}
	# OPTIONAL
	labelFilter = @{
		# REQUIRED
		labelFilterParams = @(
			@{
				# REQUIRED
				filterType = $someGcpNativeLabelFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpNativeLabelFilterType]) for enum values.
				# REQUIRED
				labelKey = $someString
				# REQUIRED
				labelValue = $someString
			}
		)
	}
	# OPTIONAL
	regionFilter = @{
		# REQUIRED
		regions = @(
			$someString
		)
	}
	# OPTIONAL
	relicFilter = @{
		# REQUIRED
		relic = $someBoolean
	}
}"
            );
        }

        // Create new GraphQL Query:
        // gcpCloudAccountGetProject(input: GcpCloudAccountGetProjectReq!): GcpCloudAccountGetProjectResponse!
        internal void InitQueryGcpCloudAccountGetProject()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GcpCloudAccountGetProjectReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpCloudAccountGetProject",
                "($input: GcpCloudAccountGetProjectReq!)",
                "GcpCloudAccountGetProjectResponse",
                Query.GcpCloudAccountGetProject,
                Query.GcpCloudAccountGetProjectFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	projectId = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // gcpCloudAccountGrantedPermissionsGroups(cloudAccountId: UUID!, feature: CloudAccountFeature): [CloudAccountFeaturePermission!]!
        internal void InitQueryGcpCloudAccountGrantedPermissionsGroups()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("cloudAccountId", "UUID!"),
                Tuple.Create("feature", "CloudAccountFeature"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpCloudAccountGrantedPermissionsGroups",
                "($cloudAccountId: UUID!,$feature: CloudAccountFeature)",
                "List<CloudAccountFeaturePermission>",
                Query.GcpCloudAccountGrantedPermissionsGroups,
                Query.GcpCloudAccountGrantedPermissionsGroupsFieldSpec,
                @"# REQUIRED
$query.Var.cloudAccountId = $someString
# OPTIONAL
$query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // allGcpCloudAccountMissingPermissionsForAddition(sessionId: String!, projectIds: [String!]!): [GcpCloudAccountMissingPermissionsForAddition!]!
        internal void InitQueryAllGcpCloudAccountMissingPermissionsForAddition()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("sessionId", "String!"),
                Tuple.Create("projectIds", "[String!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpCloudAccountMissingPermissionsForAddition",
                "($sessionId: String!,$projectIds: [String!]!)",
                "List<GcpCloudAccountMissingPermissionsForAddition>",
                Query.AllGcpCloudAccountMissingPermissionsForAddition,
                Query.AllGcpCloudAccountMissingPermissionsForAdditionFieldSpec,
                @"# REQUIRED
$query.Var.sessionId = $someString
# REQUIRED
$query.Var.projectIds = @(
	$someString
)"
            );
        }

        // Create new GraphQL Query:
        // allGcpCloudAccountProjectsByFeature(
        //     feature: CloudAccountFeature
        //     features: [CloudAccountFeature!]
        //     projectStatusFilters: [CloudAccountStatus!]!
        //     projectSearchText: String!
        //     aggregateFeatures: Boolean
        //   ): [GcpCloudAccountProjectDetail!]!
        internal void InitQueryAllGcpCloudAccountProjectsByFeature()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("feature", "CloudAccountFeature"),
                Tuple.Create("features", "[CloudAccountFeature!]"),
                Tuple.Create("projectStatusFilters", "[CloudAccountStatus!]!"),
                Tuple.Create("projectSearchText", "String!"),
                Tuple.Create("aggregateFeatures", "Boolean"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpCloudAccountProjectsByFeature",
                "($feature: CloudAccountFeature,$features: [CloudAccountFeature!],$projectStatusFilters: [CloudAccountStatus!]!,$projectSearchText: String!,$aggregateFeatures: Boolean)",
                "List<GcpCloudAccountProjectDetail>",
                Query.AllGcpCloudAccountProjectsByFeature,
                Query.AllGcpCloudAccountProjectsByFeatureFieldSpec,
                @"# OPTIONAL
$query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
# OPTIONAL
$query.Var.features = @(
	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
)
# REQUIRED
$query.Var.projectStatusFilters = @(
	$someCloudAccountStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountStatus]) for enum values.
)
# REQUIRED
$query.Var.projectSearchText = $someString
# OPTIONAL
$query.Var.aggregateFeatures = $someBoolean"
            );
        }

        // Create new GraphQL Query:
        // allGcpCloudAccountProjectsForOauth(sessionId: String!, features: [CloudAccountFeature!]!, checkPermissions: Boolean!): [GcpCloudAccountProjectForOauth!]!
        internal void InitQueryAllGcpCloudAccountProjectsForOauth()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("sessionId", "String!"),
                Tuple.Create("features", "[CloudAccountFeature!]!"),
                Tuple.Create("checkPermissions", "Boolean!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpCloudAccountProjectsForOauth",
                "($sessionId: String!,$features: [CloudAccountFeature!]!,$checkPermissions: Boolean!)",
                "List<GcpCloudAccountProjectForOauth>",
                Query.AllGcpCloudAccountProjectsForOauth,
                Query.AllGcpCloudAccountProjectsForOauthFieldSpec,
                @"# REQUIRED
$query.Var.sessionId = $someString
# REQUIRED
$query.Var.features = @(
	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
)
# REQUIRED
$query.Var.checkPermissions = $someBoolean"
            );
        }

        // Create new GraphQL Query:
        // gcpCloudSqlInstance(gcpCloudSqlInstanceRubrikId: UUID!): GcpCloudSqlInstance!
        internal void InitQueryGcpCloudSqlInstance()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("gcpCloudSqlInstanceRubrikId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpCloudSqlInstance",
                "($gcpCloudSqlInstanceRubrikId: UUID!)",
                "GcpCloudSqlInstance",
                Query.GcpCloudSqlInstance,
                Query.GcpCloudSqlInstanceFieldSpec,
                @"# REQUIRED
$query.Var.gcpCloudSqlInstanceRubrikId = $someString"
            );
        }

        // Create new GraphQL Query:
        // gcpCloudSqlInstances(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortBy: GcpCloudSqlInstanceSortFields
        //     sortOrder: SortOrder
        //     cloudSqlInstanceFilters: GcpCloudSqlInstanceFilters
        //   ): GcpCloudSqlInstanceConnection!
        internal void InitQueryGcpCloudSqlInstances()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortBy", "GcpCloudSqlInstanceSortFields"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("cloudSqlInstanceFilters", "GcpCloudSqlInstanceFilters"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpCloudSqlInstances",
                "($first: Int,$after: String,$last: Int,$before: String,$sortBy: GcpCloudSqlInstanceSortFields,$sortOrder: SortOrder,$cloudSqlInstanceFilters: GcpCloudSqlInstanceFilters)",
                "GcpCloudSqlInstanceConnection",
                Query.GcpCloudSqlInstances,
                Query.GcpCloudSqlInstancesFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortBy = $someGcpCloudSqlInstanceSortFields # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlInstanceSortFields]) for enum values.
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.cloudSqlInstanceFilters = @{
	# OPTIONAL
	nameOrIdSubstringFilter = @{
		# REQUIRED
		nameOrIdSubstring = $someString
	}
	# OPTIONAL
	effectiveSlaFilter = @{
		# REQUIRED
		effectiveSlaIds = @(
			$someString
		)
	}
	# OPTIONAL
	projectFilter = @{
		# REQUIRED
		projectIds = @(
			$someString
		)
	}
	# OPTIONAL
	regionFilter = @{
		# REQUIRED
		regions = @(
			$someString
		)
	}
	# OPTIONAL
	labelFilter = @{
		# REQUIRED
		labelFilterParams = @(
			@{
				# REQUIRED
				filterType = $someGcpNativeLabelFilterType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpNativeLabelFilterType]) for enum values.
				# REQUIRED
				labelKey = $someString
				# REQUIRED
				labelValue = $someString
			}
		)
	}
	# OPTIONAL
	engineTypeFilter = @{
		# REQUIRED
		engineTypes = @(
			$someGcpCloudSqlEngineType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEngineType]) for enum values.
		)
	}
	# OPTIONAL
	relicFilter = @{
		# REQUIRED
		relic = $someBoolean
	}
}"
            );
        }

        // Create new GraphQL Query:
        // gcpExocomputeConfigs(input: GcpGetExocomputeConfigsReq!): GcpGetExocomputeConfigsReply!
        internal void InitQueryGcpExocomputeConfigs()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GcpGetExocomputeConfigsReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpExocomputeConfigs",
                "($input: GcpGetExocomputeConfigsReq!)",
                "GcpGetExocomputeConfigsReply",
                Query.GcpExocomputeConfigs,
                Query.GcpExocomputeConfigsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	accountId = $someString
	# REQUIRED
	cloudAccountId = $someString
	# OPTIONAL
	regions = @(
		$someGcpCloudAccountRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudAccountRegion]) for enum values.
	)
	# OPTIONAL
	showHealthCheckStatus = $someBoolean
}"
            );
        }

        // Create new GraphQL Query:
        // gcpExocomputePrivateContainerRegistry: GetGcpExocomputePrivateContainerRegistryReply!
        internal void InitQueryGcpExocomputePrivateContainerRegistry()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpExocomputePrivateContainerRegistry",
                "",
                "GetGcpExocomputePrivateContainerRegistryReply",
                Query.GcpExocomputePrivateContainerRegistry,
                Query.GcpExocomputePrivateContainerRegistryFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // allFeaturePermissionsForGcpCloudAccount(feature: CloudAccountFeature!): [GcpPermission!]!
        internal void InitQueryAllFeaturePermissionsForGcpCloudAccount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("feature", "CloudAccountFeature!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllFeaturePermissionsForGcpCloudAccount",
                "($feature: CloudAccountFeature!)",
                "List<GcpPermission>",
                Query.AllFeaturePermissionsForGcpCloudAccount,
                Query.AllFeaturePermissionsForGcpCloudAccountFieldSpec,
                @"# REQUIRED
$query.Var.feature = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // gcpGetDefaultCredentialsServiceAccount: String!
        internal void InitQueryGcpGetDefaultCredentialsServiceAccount()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpGetDefaultCredentialsServiceAccount",
                "",
                "System.String",
                Query.GcpGetDefaultCredentialsServiceAccount,
                Query.GcpGetDefaultCredentialsServiceAccountFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // gcpGetResourceSetupTemplate(input: GcpGetResourceSetupTemplateReq!): GcpGetResourceSetupTemplateReply!
        internal void InitQueryGcpGetResourceSetupTemplate()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GcpGetResourceSetupTemplateReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpGetResourceSetupTemplate",
                "($input: GcpGetResourceSetupTemplateReq!)",
                "GcpGetResourceSetupTemplateReply",
                Query.GcpGetResourceSetupTemplate,
                Query.GcpGetResourceSetupTemplateFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	projectsWithFeatures = @(
		@{
			# OPTIONAL
			projectNativeId = $someString
			# OPTIONAL
			featuresWithPermissionGroups = @(
				@{
					# OPTIONAL
					featureType = $someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
					# OPTIONAL
					permissionsGroups = @(
						$somePermissionsGroup # Call [Enum]::GetValues([RubrikSecurityCloud.Types.PermissionsGroup]) for enum values.
					)
					# OPTIONAL
					tagBindings = @(
						@{
							# OPTIONAL
							scopeId = $someString
							# OPTIONAL
							conditions = @(
								@{
									# OPTIONAL
									keyPrefix = $someTagConditionKeyPrefix # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TagConditionKeyPrefix]) for enum values.
									# OPTIONAL
									key = $someString
									# OPTIONAL
									operator = $someTagConditionOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.TagConditionOperator]) for enum values.
									# OPTIONAL
									values = @(
										$someString
									)
								}
							)
						}
					)
				}
			)
		}
	)
	# OPTIONAL
	pcrConfig = @{
		# REQUIRED
		registryUrl = $someString
		# REQUIRED
		projectNativeId = $someString
	}
	# OPTIONAL
	projectIdToServiceAccount = @{
		# REQUIRED
		projectIdToServiceAccountList = @(
			@{
				# OPTIONAL
				key = $someString
				# OPTIONAL
				value = $someString
			}
		)
	}
}"
            );
        }

        // Create new GraphQL Query:
        // allLatestPermissionsByPermissionsGroupGcp(features: [CloudAccountFeature!]!): [GcpFeatureWithPermissionGroups!]!
        internal void InitQueryAllLatestPermissionsByPermissionsGroupGcp()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("features", "[CloudAccountFeature!]!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllLatestPermissionsByPermissionsGroupGcp",
                "($features: [CloudAccountFeature!]!)",
                "List<GcpFeatureWithPermissionGroups>",
                Query.AllLatestPermissionsByPermissionsGroupGcp,
                Query.AllLatestPermissionsByPermissionsGroupGcpFieldSpec,
                @"# REQUIRED
$query.Var.features = @(
	$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
)"
            );
        }

        // Create new GraphQL Query:
        // gcpListAllProjectsForOauth(input: GcpListAllProjectsForOauthReq!): GcpListAllProjectsForOauthReply!
        internal void InitQueryGcpListAllProjectsForOauth()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GcpListAllProjectsForOauthReq!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGcpListAllProjectsForOauth",
                "($input: GcpListAllProjectsForOauthReq!)",
                "GcpListAllProjectsForOauthReply",
                Query.GcpListAllProjectsForOauth,
                Query.GcpListAllProjectsForOauthFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	sessionId = $someString
	# REQUIRED
	features = @(
		$someCloudAccountFeature # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudAccountFeature]) for enum values.
	)
	# OPTIONAL
	filter = $someString
	# OPTIONAL
	shouldTruncate = $someBoolean
}"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeBuckets(projectId: UUID!): [GcpNativeBucket!]!
        internal void InitQueryAllGcpNativeBuckets()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeBuckets",
                "($projectId: UUID!)",
                "List<GcpNativeBucket>",
                Query.AllGcpNativeBuckets,
                Query.AllGcpNativeBucketsFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeCloudSqlInstanceTiers(
        //     projectId: UUID!
        //     region: GcpCloudAccountRegion!
        //     edition: GcpCloudSqlEdition!
        //     engineType: GcpCloudSqlEngineType!
        //   ): [String!]!
        internal void InitQueryAllGcpNativeCloudSqlInstanceTiers()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
                Tuple.Create("region", "GcpCloudAccountRegion!"),
                Tuple.Create("edition", "GcpCloudSqlEdition!"),
                Tuple.Create("engineType", "GcpCloudSqlEngineType!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeCloudSqlInstanceTiers",
                "($projectId: UUID!,$region: GcpCloudAccountRegion!,$edition: GcpCloudSqlEdition!,$engineType: GcpCloudSqlEngineType!)",
                "List<System.String>",
                Query.AllGcpNativeCloudSqlInstanceTiers,
                Query.AllGcpNativeCloudSqlInstanceTiersFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString
# REQUIRED
$query.Var.region = $someGcpCloudAccountRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudAccountRegion]) for enum values.
# REQUIRED
$query.Var.edition = $someGcpCloudSqlEdition # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEdition]) for enum values.
# REQUIRED
$query.Var.engineType = $someGcpCloudSqlEngineType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GcpCloudSqlEngineType]) for enum values."
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeCompatibleMachineTypes(targetZone: String!, snapshotId: UUID!): [String!]!
        internal void InitQueryAllGcpNativeCompatibleMachineTypes()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("targetZone", "String!"),
                Tuple.Create("snapshotId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeCompatibleMachineTypes",
                "($targetZone: String!,$snapshotId: UUID!)",
                "List<System.String>",
                Query.AllGcpNativeCompatibleMachineTypes,
                Query.AllGcpNativeCompatibleMachineTypesFieldSpec,
                @"# REQUIRED
$query.Var.targetZone = $someString
# REQUIRED
$query.Var.snapshotId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeNetworks(projectId: UUID!): [GcpNativeNetwork!]!
        internal void InitQueryAllGcpNativeNetworks()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeNetworks",
                "($projectId: UUID!)",
                "List<GcpNativeNetwork>",
                Query.AllGcpNativeNetworks,
                Query.AllGcpNativeNetworksFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeNetworksByCloudAccountId(cloudAccountId: UUID!): [GcpNetwork!]!
        internal void InitQueryAllGcpNativeNetworksByCloudAccountId()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("cloudAccountId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeNetworksByCloudAccountId",
                "($cloudAccountId: UUID!)",
                "List<GcpNetwork>",
                Query.AllGcpNativeNetworksByCloudAccountId,
                Query.AllGcpNativeNetworksByCloudAccountIdFieldSpec,
                @"# REQUIRED
$query.Var.cloudAccountId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeProjectsWithAccessibleNetworks(projectId: UUID!): [NetworkHostProject!]!
        internal void InitQueryAllGcpNativeProjectsWithAccessibleNetworks()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeProjectsWithAccessibleNetworks",
                "($projectId: UUID!)",
                "List<NetworkHostProject>",
                Query.AllGcpNativeProjectsWithAccessibleNetworks,
                Query.AllGcpNativeProjectsWithAccessibleNetworksFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeRegions(projectId: UUID!): [GcpNativeRegion!]!
        internal void InitQueryAllGcpNativeRegions()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeRegions",
                "($projectId: UUID!)",
                "List<GcpNativeRegion>",
                Query.AllGcpNativeRegions,
                Query.AllGcpNativeRegionsFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredMachineTypes: [String!]!
        internal void InitQueryAllGcpNativeStoredMachineTypes()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredMachineTypes",
                "",
                "List<System.String>",
                Query.AllGcpNativeStoredMachineTypes,
                Query.AllGcpNativeStoredMachineTypesFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredMachineTypesInProject(projectId: UUID!): [String!]!
        internal void InitQueryAllGcpNativeStoredMachineTypesInProject()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredMachineTypesInProject",
                "($projectId: UUID!)",
                "List<System.String>",
                Query.AllGcpNativeStoredMachineTypesInProject,
                Query.AllGcpNativeStoredMachineTypesInProjectFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredNetworkNames: [String!]!
        internal void InitQueryAllGcpNativeStoredNetworkNames()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredNetworkNames",
                "",
                "List<System.String>",
                Query.AllGcpNativeStoredNetworkNames,
                Query.AllGcpNativeStoredNetworkNamesFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredNetworkNamesInProject(projectId: UUID!): [String!]!
        internal void InitQueryAllGcpNativeStoredNetworkNamesInProject()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredNetworkNamesInProject",
                "($projectId: UUID!)",
                "List<System.String>",
                Query.AllGcpNativeStoredNetworkNamesInProject,
                Query.AllGcpNativeStoredNetworkNamesInProjectFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredRegions: [String!]!
        internal void InitQueryAllGcpNativeStoredRegions()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredRegions",
                "",
                "List<System.String>",
                Query.AllGcpNativeStoredRegions,
                Query.AllGcpNativeStoredRegionsFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // allGcpNativeStoredRegionsInProject(projectId: UUID!): [String!]!
        internal void InitQueryAllGcpNativeStoredRegionsInProject()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("projectId", "UUID!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAllGcpNativeStoredRegionsInProject",
                "($projectId: UUID!)",
                "List<System.String>",
                Query.AllGcpNativeStoredRegionsInProject,
                Query.AllGcpNativeStoredRegionsInProjectFieldSpec,
                @"# REQUIRED
$query.Var.projectId = $someString"
            );
        }

        // Create new GraphQL Query:
        // validateGcpPcrServiceAccount(input: ValidateGcpPcrServiceAccountInput!): ValidateGcpPcrServiceAccountReply!
        internal void InitQueryValidateGcpPcrServiceAccount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ValidateGcpPcrServiceAccountInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryValidateGcpPcrServiceAccount",
                "($input: ValidateGcpPcrServiceAccountInput!)",
                "ValidateGcpPcrServiceAccountReply",
                Query.ValidateGcpPcrServiceAccount,
                Query.ValidateGcpPcrServiceAccountFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	serviceAccountEmail = $someString
	# REQUIRED
	serviceAccountOwnershipToken = $someString
}"
            );
        }


    } // class New_RscQueryGcp
}