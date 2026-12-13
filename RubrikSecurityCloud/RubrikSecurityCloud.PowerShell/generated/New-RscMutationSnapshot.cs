// New-RscMutationSnapshot.cs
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
    /// Create a new RscQuery object for any of the 39
    /// operations in the 'Snapshot' API domain:
    /// BatchQuarantine, BatchReleaseFromQuarantine, BulkTierExistings, CreateDomainController, CreateDownloadForVolumeGroup, CreateFileset, CreateOnDemandMysqldbInstance, CreatePureStorageProtectionGroup, CreateVapps, DeleteCloudWorkloadSnapshot, DeleteFilesetSnapshots, DeleteOkta, DeleteUnmanageds, Deletes, DeletesOfObjects, DeletesOfUnmanagedObjects, ExportFusionCompute, ExportProxmoxVm, ExportPureStorageProtectionGroup, FilesetDownloadFiles, FilesetExportFiles, RecoverGlueIcebergTable, RecoverS3TablesIcebergTable, RequestPureStorageProtectionGroupForceFull, RestoreDomainController, RestoreFilesFromFusionCompute, RestoreOpenstackVmFiles, RestoreVolumeGroupFiles, StartEc2InstanceExportJob, StartRecoverDynamoDbJob, StartRecoverS3Job, TakeCloudDirect, TakeOktaOnDemand, TakeOnDemand, TakeOnDemandSaas, TakeOnDemandSync, TakeSaasOnDemand, UploadDatabaseToBlobstore, or UploadOnDemand.
    /// </summary>
    /// <description>
    /// New-RscMutationSnapshot creates a new
    /// mutation object for operations
    /// in the 'Snapshot' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 39 operations
    /// in the 'Snapshot' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: BatchQuarantine, BatchReleaseFromQuarantine, BulkTierExistings, CreateDomainController, CreateDownloadForVolumeGroup, CreateFileset, CreateOnDemandMysqldbInstance, CreatePureStorageProtectionGroup, CreateVapps, DeleteCloudWorkloadSnapshot, DeleteFilesetSnapshots, DeleteOkta, DeleteUnmanageds, Deletes, DeletesOfObjects, DeletesOfUnmanagedObjects, ExportFusionCompute, ExportProxmoxVm, ExportPureStorageProtectionGroup, FilesetDownloadFiles, FilesetExportFiles, RecoverGlueIcebergTable, RecoverS3TablesIcebergTable, RequestPureStorageProtectionGroupForceFull, RestoreDomainController, RestoreFilesFromFusionCompute, RestoreOpenstackVmFiles, RestoreVolumeGroupFiles, StartEc2InstanceExportJob, StartRecoverDynamoDbJob, StartRecoverS3Job, TakeCloudDirect, TakeOktaOnDemand, TakeOnDemand, TakeOnDemandSaas, TakeOnDemandSync, TakeSaasOnDemand, UploadDatabaseToBlobstore, or UploadOnDemand.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscMutationSnapshot -BatchQuarantine).Info().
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
    /// (New-RscMutationSnapshot -BatchQuarantine).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the BatchQuarantine operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: BatchQuarantine
    /// 
    /// $query = New-RscMutationSnapshot -Operation BatchQuarantine
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	quarantineSpecs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			snapshotId = $someString
    /// 			# REQUIRED
    /// 			filesDetails = @(
    /// 				@{
    /// 					# REQUIRED
    /// 					fileName = $someString
    /// 				}
    /// 			)
    /// 		}
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: BatchQuarantineSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the BatchReleaseFromQuarantine operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: BatchReleaseFromQuarantine
    /// 
    /// $query = New-RscMutationSnapshot -Operation BatchReleaseFromQuarantine
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	quarantineSpecs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			snapshotId = $someString
    /// 			# REQUIRED
    /// 			filesDetails = @(
    /// 				@{
    /// 					# REQUIRED
    /// 					fileName = $someString
    /// 				}
    /// 			)
    /// 		}
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: BatchReleaseFromQuarantineSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the BulkTierExistings operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: BulkTierExistings
    /// 
    /// $query = New-RscMutationSnapshot -Operation BulkTierExistings
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	objectTierInfo = @{
    /// 		# OPTIONAL
    /// 		locationId = $someString
    /// 		# REQUIRED
    /// 		objectIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateDomainController operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreateDomainController
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreateDomainController
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		slaId = $someString
    /// 	}
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateDownloadForVolumeGroup operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreateDownloadForVolumeGroup
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreateDownloadForVolumeGroup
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
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateFileset operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreateFileset
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreateFileset
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		slaId = $someString
    /// 	}
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateOnDemandMysqldbInstance operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreateOnDemandMysqldbInstance
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreateOnDemandMysqldbInstance
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# OPTIONAL
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		baseOnDemandSnapshotConfig = @{
    /// 			# OPTIONAL
    /// 			slaId = $someString
    /// 		}
    /// 		# OPTIONAL
    /// 		snapshotType = $someMysqldbOnDemandSnapshotConfigSnapshotType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.MysqldbOnDemandSnapshotConfigSnapshotType]) for enum values.
    /// 	}
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreatePureStorageProtectionGroup operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreatePureStorageProtectionGroup
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreatePureStorageProtectionGroup
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# OPTIONAL
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		slaId = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateVapps operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: CreateVapps
    /// 
    /// $query = New-RscMutationSnapshot -Operation CreateVapps
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	inputs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			config = @{
    /// 				# OPTIONAL
    /// 				slaId = $someString
    /// 			}
    /// 			# REQUIRED
    /// 			id = $someString
    /// 		}
    /// 	)
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CreateVappSnapshotsReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the DeleteCloudWorkloadSnapshot operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeleteCloudWorkloadSnapshot
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeleteCloudWorkloadSnapshot
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	snapshotId = $someString
    /// }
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
    /// Runs the DeleteFilesetSnapshots operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeleteFilesetSnapshots
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeleteFilesetSnapshots
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// 	# REQUIRED
    /// 	id = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ResponseSuccess
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the DeleteOkta operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeleteOkta
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeleteOkta
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// }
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
    /// Runs the DeleteUnmanageds operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeleteUnmanageds
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeleteUnmanageds
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	snapshotIds = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RequestSuccess
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Deletes operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: Deletes
    /// 
    /// $query = New-RscMutationSnapshot -Operation Deletes
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	snapshotIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	locationIds = @(
    /// 		$someString
    /// 	)
    /// }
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
    /// Runs the DeletesOfObjects operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeletesOfObjects
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeletesOfObjects
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	objectIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	locationIds = @(
    /// 		$someString
    /// 	)
    /// }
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
    /// Runs the DeletesOfUnmanagedObjects operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: DeletesOfUnmanagedObjects
    /// 
    /// $query = New-RscMutationSnapshot -Operation DeletesOfUnmanagedObjects
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	objectIds = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RequestSuccess
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ExportFusionCompute operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: ExportFusionCompute
    /// 
    /// $query = New-RscMutationSnapshot -Operation ExportFusionCompute
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		targetHostId = $someString
    /// 		# REQUIRED
    /// 		snapshotId = $someString
    /// 		# OPTIONAL
    /// 		targetClusterId = $someString
    /// 		# OPTIONAL
    /// 		shouldPowerOn = $someBoolean
    /// 		# OPTIONAL
    /// 		targetDatastoreId = $someString
    /// 		# OPTIONAL
    /// 		diskToDatastoreMap = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				datastoreId = $someString
    /// 				# REQUIRED
    /// 				diskId = $someString
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		recoveredVmName = $someString
    /// 		# OPTIONAL
    /// 		networkToNicMap = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				nicId = $someString
    /// 				# REQUIRED
    /// 				networkId = $someString
    /// 			}
    /// 		)
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ExportProxmoxVm operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: ExportProxmoxVm
    /// 
    /// $query = New-RscMutationSnapshot -Operation ExportProxmoxVm
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		vmId = $someInt
    /// 		# OPTIONAL
    /// 		shouldDisconnectNetwork = $someBoolean
    /// 		# OPTIONAL
    /// 		powerOn = $someBoolean
    /// 		# OPTIONAL
    /// 		storageId = $someString
    /// 		# OPTIONAL
    /// 		diskToStorageMap = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				storageId = $someString
    /// 				# REQUIRED
    /// 				diskId = $someString
    /// 			}
    /// 		)
    /// 		# REQUIRED
    /// 		snapshotId = $someString
    /// 		# OPTIONAL
    /// 		shouldRestoreFirewallConfig = $someBoolean
    /// 		# REQUIRED
    /// 		nodeId = $someString
    /// 		# OPTIONAL
    /// 		nicNetworkMappings = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				nicKey = $someString
    /// 				# REQUIRED
    /// 				networkId = $someString
    /// 			}
    /// 		)
    /// 		# REQUIRED
    /// 		networkId = $someString
    /// 		# OPTIONAL
    /// 		shouldPreserveMacAddress = $someBoolean
    /// 		# OPTIONAL
    /// 		shouldRestoreDiskSettings = $someBoolean
    /// 		# OPTIONAL
    /// 		vmName = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ExportPureStorageProtectionGroup operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: ExportPureStorageProtectionGroup
    /// 
    /// $query = New-RscMutationSnapshot -Operation ExportPureStorageProtectionGroup
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		arrayId = $someString
    /// 		# OPTIONAL
    /// 		protectionGroupName = $someString
    /// 		# OPTIONAL
    /// 		snapshotVolumeIds = @(
    /// 			$someString
    /// 		)
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the FilesetDownloadFiles operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: FilesetDownloadFiles
    /// 
    /// $query = New-RscMutationSnapshot -Operation FilesetDownloadFiles
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		sourceDirs = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		legalHoldDownloadConfig = @{
    /// 			# REQUIRED
    /// 			isLegalHoldDownload = $someBoolean
    /// 		}
    /// 		# OPTIONAL
    /// 		shouldUseStrongEncryption = $someBoolean
    /// 		# OPTIONAL
    /// 		zipPassword = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	deltaTypeFilter = @(
    /// 		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	nextSnapshotFid = $someString
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// 	# OPTIONAL
    /// 	zipPassword = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the FilesetExportFiles operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: FilesetExportFiles
    /// 
    /// $query = New-RscMutationSnapshot -Operation FilesetExportFiles
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		exportPathPairs = @(
    /// 			@{
    /// 				# OPTIONAL
    /// 				exportPathPair = @{
    /// 					# REQUIRED
    /// 					dstPath = $someString
    /// 					# REQUIRED
    /// 					srcPath = $someString
    /// 				}
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		hostId = $someString
    /// 		# OPTIONAL
    /// 		ignoreErrors = $someBoolean
    /// 		# OPTIONAL
    /// 		shareId = $someString
    /// 		# OPTIONAL
    /// 		excludePaths = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		recoveryPurpose = $someFilesetExportFilesJobConfigRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilesetExportFilesJobConfigRecoveryPurpose]) for enum values.
    /// 		# OPTIONAL
    /// 		shouldRecreateDirectoryStructure = $someBoolean
    /// 		# OPTIONAL
    /// 		postRestoreScript = $someString
    /// 		# OPTIONAL
    /// 		shouldRestoreOnlyAcls = $someBoolean
    /// 	}
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	osType = $someGuestOsType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GuestOsType]) for enum values.
    /// 	# REQUIRED
    /// 	shareType = $someShareTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ShareTypeEnum]) for enum values.
    /// 	# OPTIONAL
    /// 	deltaTypeFilter = @(
    /// 		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	nextSnapshotFid = $someString
    /// 	# OPTIONAL
    /// 	recoveryPurpose = $someRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryPurpose]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RecoverGlueIcebergTable operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RecoverGlueIcebergTable
    /// 
    /// $query = New-RscMutationSnapshot -Operation RecoverGlueIcebergTable
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	sourceTableId = $someString
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	inPlace = @{
    /// 		# OPTIONAL
    /// 		branchName = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	exportToExistingTable = @{
    /// 		# REQUIRED
    /// 		destTableId = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	exportToNewTable = @{
    /// 		# REQUIRED
    /// 		destDatabaseId = $someString
    /// 		# REQUIRED
    /// 		tableName = $someString
    /// 		# REQUIRED
    /// 		tableDataLocation = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RecoverGlueIcebergTableSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RecoverS3TablesIcebergTable operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RecoverS3TablesIcebergTable
    /// 
    /// $query = New-RscMutationSnapshot -Operation RecoverS3TablesIcebergTable
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	sourceTableId = $someString
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	inPlace = @{
    /// 		# OPTIONAL
    /// 		branchName = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	exportToExistingTable = @{
    /// 		# REQUIRED
    /// 		destTableId = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	exportToNewTable = @{
    /// 		# REQUIRED
    /// 		destTableBucketId = $someString
    /// 		# REQUIRED
    /// 		destNamespaceId = $someString
    /// 		# REQUIRED
    /// 		destTableName = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RecoverS3TablesIcebergTableSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RequestPureStorageProtectionGroupForceFull operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RequestPureStorageProtectionGroupForceFull
    /// 
    /// $query = New-RscMutationSnapshot -Operation RequestPureStorageProtectionGroupForceFull
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	forceFullRequest = @{
    /// 		# OPTIONAL
    /// 		volumeInfos = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				volumeId = $someString
    /// 				# OPTIONAL
    /// 				shouldDedupe = $someBoolean
    /// 			}
    /// 		)
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RequestPureStorageProtectionGroupForceFullSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreDomainController operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RestoreDomainController
    /// 
    /// $query = New-RscMutationSnapshot -Operation RestoreDomainController
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		domainControllerRestoreConfigs = @(
    /// 			@{
    /// 				# OPTIONAL
    /// 				hostId = $someString
    /// 				# REQUIRED
    /// 				snapshotId = $someString
    /// 				# OPTIONAL
    /// 				recoveryMethod = $someRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryMethod]) for enum values.
    /// 				# OPTIONAL
    /// 				dsrmAdminPassword = $someString
    /// 			}
    /// 		)
    /// 		# REQUIRED
    /// 		shouldPerformAuthoritativeAdObjectsRestore = $someBoolean
    /// 		# REQUIRED
    /// 		shouldPerformAuthoritativeSysvolRestore = $someBoolean
    /// 		# OPTIONAL
    /// 		snapshotForAuthoritativeRestore = $someString
    /// 		# OPTIONAL
    /// 		networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreFilesFromFusionCompute operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RestoreFilesFromFusionCompute
    /// 
    /// $query = New-RscMutationSnapshot -Operation RestoreFilesFromFusionCompute
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		restoreConfig = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				path = $someString
    /// 				# REQUIRED
    /// 				restorePath = $someString
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		targetVmId = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreOpenstackVmFiles operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RestoreOpenstackVmFiles
    /// 
    /// $query = New-RscMutationSnapshot -Operation RestoreOpenstackVmFiles
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		restoreConfig = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				path = $someString
    /// 				# REQUIRED
    /// 				restorePath = $someString
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		targetVmId = $someString
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreVolumeGroupFiles operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: RestoreVolumeGroupFiles
    /// 
    /// $query = New-RscMutationSnapshot -Operation RestoreVolumeGroupFiles
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# REQUIRED
    /// 		restoreConfigs = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				path = $someString
    /// 				# REQUIRED
    /// 				restorePath = $someString
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		targetHostId = $someString
    /// 		# OPTIONAL
    /// 		shouldIgnoreError = $someBoolean
    /// 	}
    /// 	# OPTIONAL
    /// 	deltaTypeFilter = @(
    /// 		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	nextSnapshotFid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the StartEc2InstanceExportJob operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: StartEc2InstanceExportJob
    /// 
    /// $query = New-RscMutationSnapshot -Operation StartEc2InstanceExportJob
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	snapshotId = $someString
    /// 	# REQUIRED
    /// 	destinationAwsAccountRubrikId = $someString
    /// 	# OPTIONAL
    /// 	instanceType = $someAwsNativeEc2InstanceType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeEc2InstanceType]) for enum values.
    /// 	# OPTIONAL
    /// 	ec2InstanceType = $someString
    /// 	# REQUIRED
    /// 	instanceName = $someString
    /// 	# REQUIRED
    /// 	securityGroupIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	subnetId = $someString
    /// 	# REQUIRED
    /// 	destinationRegionId = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
    /// 	# REQUIRED
    /// 	shouldCopyTags = $someBoolean
    /// 	# OPTIONAL
    /// 	kmsKeyId = $someString
    /// 	# OPTIONAL
    /// 	sshKeyPairName = $someString
    /// 	# OPTIONAL
    /// 	exportInstanceInPoweredOffState = $someBoolean
    /// 	# OPTIONAL
    /// 	snapshotType = $someSnapshotType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SnapshotType]) for enum values.
    /// 	# OPTIONAL
    /// 	amiId = $someString
    /// 	# OPTIONAL
    /// 	iamInstanceProfileArn = $someString
    /// 	# OPTIONAL
    /// 	archivedSnapshotId = $someString
    /// 	# OPTIONAL
    /// 	dedicatedHostId = $someString
    /// 	# OPTIONAL
    /// 	placement = @{
    /// 		# REQUIRED
    /// 		tenancyType = $someAwsInstanceTenancyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsInstanceTenancyType]) for enum values.
    /// 		# OPTIONAL
    /// 		hostId = $someString
    /// 		# OPTIONAL
    /// 		hostResourceGroupArn = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	shouldResurrectSnapshot = $someBoolean
    /// 	# OPTIONAL
    /// 	retrievalTier = $someAwsRetrievalTier # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsRetrievalTier]) for enum values.
    /// 	# OPTIONAL
    /// 	recoveryPurpose = $someRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryPurpose]) for enum values.
    /// 	# OPTIONAL
    /// 	surgicalRecoveryConfig = @{
    /// 		# OPTIONAL
    /// 		quarantinedFiles = @{
    /// 			# OPTIONAL
    /// 			shouldSkipCleanVersionRecovery = $someBoolean
    /// 			# OPTIONAL
    /// 			skippedFilePaths = @(
    /// 				$someString
    /// 			)
    /// 		}
    /// 		# OPTIONAL
    /// 		encryptedFiles = @{
    /// 			# OPTIONAL
    /// 			shouldRecoverCleanVersions = $someBoolean
    /// 			# OPTIONAL
    /// 			excludedExtensions = @(
    /// 				$someString
    /// 			)
    /// 		}
    /// 	}
    /// 	# OPTIONAL
    /// 	customTags = @{
    /// 		# REQUIRED
    /// 		tagList = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				key = $someString
    /// 				# REQUIRED
    /// 				value = $someString
    /// 			}
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	recoveryVolumeIds = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	amiAccountId = $someString
    /// 	# OPTIONAL
    /// 	amiRegionId = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
    /// 	# OPTIONAL
    /// 	instanceProperties = @{
    /// 		# OPTIONAL
    /// 		imdsHttpTokens = $someEc2HttpTokensState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2HttpTokensState]) for enum values.
    /// 		# OPTIONAL
    /// 		imdsHttpEndpoint = $someEc2InstanceMetadataEndpointState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2InstanceMetadataEndpointState]) for enum values.
    /// 		# OPTIONAL
    /// 		imdsHttpPutResponseHopLimit = $someInt
    /// 		# OPTIONAL
    /// 		imdsInstanceMetadataTags = $someEc2InstanceMetadataTagsState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2InstanceMetadataTagsState]) for enum values.
    /// 		# OPTIONAL
    /// 		terminationProtection = $someBoolean
    /// 		# OPTIONAL
    /// 		detailedMonitoring = $someBoolean
    /// 		# OPTIONAL
    /// 		volumes = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				devicePath = $someString
    /// 				# OPTIONAL
    /// 				sourceVolumeNativeId = $someString
    /// 				# OPTIONAL
    /// 				deleteOnTermination = $someBoolean
    /// 			}
    /// 		)
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the StartRecoverDynamoDbJob operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: StartRecoverDynamoDbJob
    /// 
    /// $query = New-RscMutationSnapshot -Operation StartRecoverDynamoDbJob
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadId = $someString
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	recoveryDate = $someDateTime
    /// 	# OPTIONAL
    /// 	targetAwsAccountRubrikId = $someString
    /// 	# REQUIRED
    /// 	destinationRegion = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
    /// 	# OPTIONAL
    /// 	maxRecoveryWcus = $someInt
    /// 	# REQUIRED
    /// 	recoveredTableName = $someString
    /// 	# OPTIONAL
    /// 	exportTags = $someBoolean
    /// 	# REQUIRED
    /// 	includeSecondaryIndexes = $someBoolean
    /// 	# OPTIONAL
    /// 	kmsKeyId = $someString
    /// 	# OPTIONAL
    /// 	preferRecoveryFromArchivedCopy = $someBoolean
    /// 	# OPTIONAL
    /// 	retrievalTier = $someAwsRetrievalTier # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsRetrievalTier]) for enum values.
    /// 	# OPTIONAL
    /// 	restoreDestination = $someDynamoDbRestoreDestination # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbRestoreDestination]) for enum values.
    /// 	# OPTIONAL
    /// 	search = @{
    /// 		# REQUIRED
    /// 		partitionKeyValues = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		filters = @(
    /// 			@{
    /// 				# OPTIONAL
    /// 				fieldName = $someString
    /// 				# OPTIONAL
    /// 				operator = $someCloudNativeSearchOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudNativeSearchOperator]) for enum values.
    /// 				# OPTIONAL
    /// 				values = @(
    /// 					$someString
    /// 				)
    /// 			}
    /// 		)
    /// 	}
    /// 	# OPTIONAL
    /// 	overwrite = @{
    /// 		# REQUIRED
    /// 		mode = $someDynamoDbOverwriteMode # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbOverwriteMode]) for enum values.
    /// 		# OPTIONAL
    /// 		conditionalTimestampField = $someString
    /// 		# OPTIONAL
    /// 		conditionalTimestampValue = $someDateTime
    /// 	}
    /// 	# OPTIONAL
    /// 	ttl = @{
    /// 		# REQUIRED
    /// 		handling = $someDynamoDbTtlHandling # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbTtlHandling]) for enum values.
    /// 		# OPTIONAL
    /// 		customExpiry = $someDateTime
    /// 	}
    /// 	# OPTIONAL
    /// 	customAttribute = @{
    /// 		# REQUIRED
    /// 		name = $someString
    /// 		# REQUIRED
    /// 		value = $someString
    /// 	}
    /// 	# OPTIONAL
    /// 	s3ExportTarget = @{
    /// 		# REQUIRED
    /// 		bucket = $someString
    /// 		# OPTIONAL
    /// 		prefix = $someString
    /// 		# OPTIONAL
    /// 		region = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the StartRecoverS3Job operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: StartRecoverS3Job
    /// 
    /// $query = New-RscMutationSnapshot -Operation StartRecoverS3Job
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadId = $someString
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	restoreDate = $someDateTime
    /// 	# REQUIRED
    /// 	destinationBucketArn = $someString
    /// 	# REQUIRED
    /// 	shouldRecoverFullBucket = $someBoolean
    /// 	# REQUIRED
    /// 	objectKeys = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	regexPatterns = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	targetAwsAccountRubrikId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeCloudDirect operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeCloudDirect
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeCloudDirect
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	objectFid = $someString
    /// 	# OPTIONAL
    /// 	slaId = $someString
    /// 	# OPTIONAL
    /// 	exclusions = @(
    /// 		@{
    /// 			# OPTIONAL
    /// 			path = $someString
    /// 			# OPTIONAL
    /// 			pattern = $someString
    /// 		}
    /// 	)
    /// 	# OPTIONAL
    /// 	userNote = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: BatchAsyncRequestStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeOktaOnDemand operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeOktaOnDemand
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeOktaOnDemand
    /// 
    /// # REQUIRED
    /// $query.Var.tenandIds = @(
    /// 	$someString
    /// )
    /// # OPTIONAL
    /// $query.Var.slaId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: BatchAsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeOnDemand operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeOnDemand
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeOnDemand
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	slaId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: TakeOnDemandSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeOnDemandSaas operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeOnDemandSaas
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeOnDemandSaas
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	saasAppType = $someSaasApplicationType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SaasApplicationType]) for enum values.
    /// 	# OPTIONAL
    /// 	slaId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: TakeOnDemandSaasSnapshotReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeOnDemandSync operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeOnDemandSync
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeOnDemandSync
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadIds = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	slaId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: TakeOnDemandSnapshotSyncReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the TakeSaasOnDemand operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: TakeSaasOnDemand
    /// 
    /// $query = New-RscMutationSnapshot -Operation TakeSaasOnDemand
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	workloadIds = @(
    /// 		$someString
    /// 	)
    /// 	# REQUIRED
    /// 	saasAppType = $someSaasAppType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SaasAppType]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: BatchAsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the UploadDatabaseToBlobstore operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: UploadDatabaseToBlobstore
    /// 
    /// $query = New-RscMutationSnapshot -Operation UploadDatabaseToBlobstore
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	targetStorageAccountConfigInput = @{
    /// 		# REQUIRED
    /// 		subscriptionCloudAccountId = $someString
    /// 		# REQUIRED
    /// 		resourceGroupName = $someString
    /// 		# REQUIRED
    /// 		storageAccountName = $someString
    /// 		# OPTIONAL
    /// 		tags = @{
    /// 			# REQUIRED
    /// 			tagList = @(
    /// 				@{
    /// 					# REQUIRED
    /// 					key = $someString
    /// 					# REQUIRED
    /// 					value = $someString
    /// 				}
    /// 			)
    /// 		}
    /// 	}
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AsyncJobStatus
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the UploadOnDemand operation
    /// of the 'Snapshot' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Snapshot
    /// # API Operation: UploadOnDemand
    /// 
    /// $query = New-RscMutationSnapshot -Operation UploadOnDemand
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	snapshotId = $someString
    /// 	# OPTIONAL
    /// 	slaId = $someString
    /// 	# OPTIONAL
    /// 	priority = $someUploadSnapshotOnDemandPriority # Call [Enum]::GetValues([RubrikSecurityCloud.Types.UploadSnapshotOnDemandPriority]) for enum values.
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: UploadSnapshotOnDemandReply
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
        "RscMutationSnapshot",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscMutationSnapshot : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "BatchQuarantine",
                "BatchReleaseFromQuarantine",
                "BulkTierExistings",
                "CreateDomainController",
                "CreateDownloadForVolumeGroup",
                "CreateFileset",
                "CreateOnDemandMysqldbInstance",
                "CreatePureStorageProtectionGroup",
                "CreateVapps",
                "DeleteCloudWorkloadSnapshot",
                "DeleteFilesetSnapshots",
                "DeleteOkta",
                "DeleteUnmanageds",
                "Deletes",
                "DeletesOfObjects",
                "DeletesOfUnmanagedObjects",
                "ExportFusionCompute",
                "ExportProxmoxVm",
                "ExportPureStorageProtectionGroup",
                "FilesetDownloadFiles",
                "FilesetExportFiles",
                "RecoverGlueIcebergTable",
                "RecoverS3TablesIcebergTable",
                "RequestPureStorageProtectionGroupForceFull",
                "RestoreDomainController",
                "RestoreFilesFromFusionCompute",
                "RestoreOpenstackVmFiles",
                "RestoreVolumeGroupFiles",
                "StartEc2InstanceExportJob",
                "StartRecoverDynamoDbJob",
                "StartRecoverS3Job",
                "TakeCloudDirect",
                "TakeOktaOnDemand",
                "TakeOnDemand",
                "TakeOnDemandSaas",
                "TakeOnDemandSync",
                "TakeSaasOnDemand",
                "UploadDatabaseToBlobstore",
                "UploadOnDemand",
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
                    case "BatchQuarantine":
                        this.ProcessRecord_BatchQuarantine();
                        break;
                    case "BatchReleaseFromQuarantine":
                        this.ProcessRecord_BatchReleaseFromQuarantine();
                        break;
                    case "BulkTierExistings":
                        this.ProcessRecord_BulkTierExistings();
                        break;
                    case "CreateDomainController":
                        this.ProcessRecord_CreateDomainController();
                        break;
                    case "CreateDownloadForVolumeGroup":
                        this.ProcessRecord_CreateDownloadForVolumeGroup();
                        break;
                    case "CreateFileset":
                        this.ProcessRecord_CreateFileset();
                        break;
                    case "CreateOnDemandMysqldbInstance":
                        this.ProcessRecord_CreateOnDemandMysqldbInstance();
                        break;
                    case "CreatePureStorageProtectionGroup":
                        this.ProcessRecord_CreatePureStorageProtectionGroup();
                        break;
                    case "CreateVapps":
                        this.ProcessRecord_CreateVapps();
                        break;
                    case "DeleteCloudWorkloadSnapshot":
                        this.ProcessRecord_DeleteCloudWorkloadSnapshot();
                        break;
                    case "DeleteFilesetSnapshots":
                        this.ProcessRecord_DeleteFilesetSnapshots();
                        break;
                    case "DeleteOkta":
                        this.ProcessRecord_DeleteOkta();
                        break;
                    case "DeleteUnmanageds":
                        this.ProcessRecord_DeleteUnmanageds();
                        break;
                    case "Deletes":
                        this.ProcessRecord_Deletes();
                        break;
                    case "DeletesOfObjects":
                        this.ProcessRecord_DeletesOfObjects();
                        break;
                    case "DeletesOfUnmanagedObjects":
                        this.ProcessRecord_DeletesOfUnmanagedObjects();
                        break;
                    case "ExportFusionCompute":
                        this.ProcessRecord_ExportFusionCompute();
                        break;
                    case "ExportProxmoxVm":
                        this.ProcessRecord_ExportProxmoxVm();
                        break;
                    case "ExportPureStorageProtectionGroup":
                        this.ProcessRecord_ExportPureStorageProtectionGroup();
                        break;
                    case "FilesetDownloadFiles":
                        this.ProcessRecord_FilesetDownloadFiles();
                        break;
                    case "FilesetExportFiles":
                        this.ProcessRecord_FilesetExportFiles();
                        break;
                    case "RecoverGlueIcebergTable":
                        this.ProcessRecord_RecoverGlueIcebergTable();
                        break;
                    case "RecoverS3TablesIcebergTable":
                        this.ProcessRecord_RecoverS3TablesIcebergTable();
                        break;
                    case "RequestPureStorageProtectionGroupForceFull":
                        this.ProcessRecord_RequestPureStorageProtectionGroupForceFull();
                        break;
                    case "RestoreDomainController":
                        this.ProcessRecord_RestoreDomainController();
                        break;
                    case "RestoreFilesFromFusionCompute":
                        this.ProcessRecord_RestoreFilesFromFusionCompute();
                        break;
                    case "RestoreOpenstackVmFiles":
                        this.ProcessRecord_RestoreOpenstackVmFiles();
                        break;
                    case "RestoreVolumeGroupFiles":
                        this.ProcessRecord_RestoreVolumeGroupFiles();
                        break;
                    case "StartEc2InstanceExportJob":
                        this.ProcessRecord_StartEc2InstanceExportJob();
                        break;
                    case "StartRecoverDynamoDbJob":
                        this.ProcessRecord_StartRecoverDynamoDbJob();
                        break;
                    case "StartRecoverS3Job":
                        this.ProcessRecord_StartRecoverS3Job();
                        break;
                    case "TakeCloudDirect":
                        this.ProcessRecord_TakeCloudDirect();
                        break;
                    case "TakeOktaOnDemand":
                        this.ProcessRecord_TakeOktaOnDemand();
                        break;
                    case "TakeOnDemand":
                        this.ProcessRecord_TakeOnDemand();
                        break;
                    case "TakeOnDemandSaas":
                        this.ProcessRecord_TakeOnDemandSaas();
                        break;
                    case "TakeOnDemandSync":
                        this.ProcessRecord_TakeOnDemandSync();
                        break;
                    case "TakeSaasOnDemand":
                        this.ProcessRecord_TakeSaasOnDemand();
                        break;
                    case "UploadDatabaseToBlobstore":
                        this.ProcessRecord_UploadDatabaseToBlobstore();
                        break;
                    case "UploadOnDemand":
                        this.ProcessRecord_UploadOnDemand();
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
        // batchQuarantineSnapshot.
        internal void ProcessRecord_BatchQuarantine()
        {
            this._logger.name += " -BatchQuarantine";
            // Create new graphql operation batchQuarantineSnapshot
            InitMutationBatchQuarantineSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // batchReleaseFromQuarantineSnapshot.
        internal void ProcessRecord_BatchReleaseFromQuarantine()
        {
            this._logger.name += " -BatchReleaseFromQuarantine";
            // Create new graphql operation batchReleaseFromQuarantineSnapshot
            InitMutationBatchReleaseFromQuarantineSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // bulkTierExistingSnapshots.
        internal void ProcessRecord_BulkTierExistings()
        {
            this._logger.name += " -BulkTierExistings";
            // Create new graphql operation bulkTierExistingSnapshots
            InitMutationBulkTierExistingSnapshots();
        }

        // This parameter set invokes a single graphql operation:
        // createDomainControllerSnapshot.
        internal void ProcessRecord_CreateDomainController()
        {
            this._logger.name += " -CreateDomainController";
            // Create new graphql operation createDomainControllerSnapshot
            InitMutationCreateDomainControllerSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // createDownloadSnapshotForVolumeGroup.
        internal void ProcessRecord_CreateDownloadForVolumeGroup()
        {
            this._logger.name += " -CreateDownloadForVolumeGroup";
            // Create new graphql operation createDownloadSnapshotForVolumeGroup
            InitMutationCreateDownloadSnapshotForVolumeGroup();
        }

        // This parameter set invokes a single graphql operation:
        // createFilesetSnapshot.
        internal void ProcessRecord_CreateFileset()
        {
            this._logger.name += " -CreateFileset";
            // Create new graphql operation createFilesetSnapshot
            InitMutationCreateFilesetSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // createOnDemandMysqldbInstanceSnapshot.
        internal void ProcessRecord_CreateOnDemandMysqldbInstance()
        {
            this._logger.name += " -CreateOnDemandMysqldbInstance";
            // Create new graphql operation createOnDemandMysqldbInstanceSnapshot
            InitMutationCreateOnDemandMysqldbInstanceSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // createPureStorageProtectionGroupSnapshot.
        internal void ProcessRecord_CreatePureStorageProtectionGroup()
        {
            this._logger.name += " -CreatePureStorageProtectionGroup";
            // Create new graphql operation createPureStorageProtectionGroupSnapshot
            InitMutationCreatePureStorageProtectionGroupSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // createVappSnapshots.
        internal void ProcessRecord_CreateVapps()
        {
            this._logger.name += " -CreateVapps";
            // Create new graphql operation createVappSnapshots
            InitMutationCreateVappSnapshots();
        }

        // This parameter set invokes a single graphql operation:
        // deleteCloudWorkloadSnapshot.
        internal void ProcessRecord_DeleteCloudWorkloadSnapshot()
        {
            this._logger.name += " -DeleteCloudWorkloadSnapshot";
            // Create new graphql operation deleteCloudWorkloadSnapshot
            InitMutationDeleteCloudWorkloadSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // deleteFilesetSnapshots.
        internal void ProcessRecord_DeleteFilesetSnapshots()
        {
            this._logger.name += " -DeleteFilesetSnapshots";
            // Create new graphql operation deleteFilesetSnapshots
            InitMutationDeleteFilesetSnapshots();
        }

        // This parameter set invokes a single graphql operation:
        // deleteOktaSnapshot.
        internal void ProcessRecord_DeleteOkta()
        {
            this._logger.name += " -DeleteOkta";
            // Create new graphql operation deleteOktaSnapshot
            InitMutationDeleteOktaSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // deleteUnmanagedSnapshots.
        internal void ProcessRecord_DeleteUnmanageds()
        {
            this._logger.name += " -DeleteUnmanageds";
            // Create new graphql operation deleteUnmanagedSnapshots
            InitMutationDeleteUnmanagedSnapshots();
        }

        // This parameter set invokes a single graphql operation:
        // deleteSnapshots.
        internal void ProcessRecord_Deletes()
        {
            this._logger.name += " -Deletes";
            // Create new graphql operation deleteSnapshots
            InitMutationDeleteSnapshots();
        }

        // This parameter set invokes a single graphql operation:
        // deleteSnapshotsOfObjects.
        internal void ProcessRecord_DeletesOfObjects()
        {
            this._logger.name += " -DeletesOfObjects";
            // Create new graphql operation deleteSnapshotsOfObjects
            InitMutationDeleteSnapshotsOfObjects();
        }

        // This parameter set invokes a single graphql operation:
        // deleteSnapshotsOfUnmanagedObjects.
        internal void ProcessRecord_DeletesOfUnmanagedObjects()
        {
            this._logger.name += " -DeletesOfUnmanagedObjects";
            // Create new graphql operation deleteSnapshotsOfUnmanagedObjects
            InitMutationDeleteSnapshotsOfUnmanagedObjects();
        }

        // This parameter set invokes a single graphql operation:
        // exportFusionComputeSnapshot.
        internal void ProcessRecord_ExportFusionCompute()
        {
            this._logger.name += " -ExportFusionCompute";
            // Create new graphql operation exportFusionComputeSnapshot
            InitMutationExportFusionComputeSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // exportProxmoxVmSnapshot.
        internal void ProcessRecord_ExportProxmoxVm()
        {
            this._logger.name += " -ExportProxmoxVm";
            // Create new graphql operation exportProxmoxVmSnapshot
            InitMutationExportProxmoxVmSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // exportPureStorageProtectionGroupSnapshot.
        internal void ProcessRecord_ExportPureStorageProtectionGroup()
        {
            this._logger.name += " -ExportPureStorageProtectionGroup";
            // Create new graphql operation exportPureStorageProtectionGroupSnapshot
            InitMutationExportPureStorageProtectionGroupSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // filesetDownloadSnapshotFiles.
        internal void ProcessRecord_FilesetDownloadFiles()
        {
            this._logger.name += " -FilesetDownloadFiles";
            // Create new graphql operation filesetDownloadSnapshotFiles
            InitMutationFilesetDownloadSnapshotFiles();
        }

        // This parameter set invokes a single graphql operation:
        // filesetExportSnapshotFiles.
        internal void ProcessRecord_FilesetExportFiles()
        {
            this._logger.name += " -FilesetExportFiles";
            // Create new graphql operation filesetExportSnapshotFiles
            InitMutationFilesetExportSnapshotFiles();
        }

        // This parameter set invokes a single graphql operation:
        // recoverGlueIcebergTableSnapshot.
        internal void ProcessRecord_RecoverGlueIcebergTable()
        {
            this._logger.name += " -RecoverGlueIcebergTable";
            // Create new graphql operation recoverGlueIcebergTableSnapshot
            InitMutationRecoverGlueIcebergTableSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // recoverS3TablesIcebergTableSnapshot.
        internal void ProcessRecord_RecoverS3TablesIcebergTable()
        {
            this._logger.name += " -RecoverS3TablesIcebergTable";
            // Create new graphql operation recoverS3TablesIcebergTableSnapshot
            InitMutationRecoverS3TablesIcebergTableSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // requestPureStorageProtectionGroupForceFullSnapshot.
        internal void ProcessRecord_RequestPureStorageProtectionGroupForceFull()
        {
            this._logger.name += " -RequestPureStorageProtectionGroupForceFull";
            // Create new graphql operation requestPureStorageProtectionGroupForceFullSnapshot
            InitMutationRequestPureStorageProtectionGroupForceFullSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // restoreDomainControllerSnapshot.
        internal void ProcessRecord_RestoreDomainController()
        {
            this._logger.name += " -RestoreDomainController";
            // Create new graphql operation restoreDomainControllerSnapshot
            InitMutationRestoreDomainControllerSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // restoreFilesFromFusionComputeSnapshot.
        internal void ProcessRecord_RestoreFilesFromFusionCompute()
        {
            this._logger.name += " -RestoreFilesFromFusionCompute";
            // Create new graphql operation restoreFilesFromFusionComputeSnapshot
            InitMutationRestoreFilesFromFusionComputeSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // restoreOpenstackVmSnapshotFiles.
        internal void ProcessRecord_RestoreOpenstackVmFiles()
        {
            this._logger.name += " -RestoreOpenstackVmFiles";
            // Create new graphql operation restoreOpenstackVmSnapshotFiles
            InitMutationRestoreOpenstackVmSnapshotFiles();
        }

        // This parameter set invokes a single graphql operation:
        // restoreVolumeGroupSnapshotFiles.
        internal void ProcessRecord_RestoreVolumeGroupFiles()
        {
            this._logger.name += " -RestoreVolumeGroupFiles";
            // Create new graphql operation restoreVolumeGroupSnapshotFiles
            InitMutationRestoreVolumeGroupSnapshotFiles();
        }

        // This parameter set invokes a single graphql operation:
        // startEc2InstanceSnapshotExportJob.
        internal void ProcessRecord_StartEc2InstanceExportJob()
        {
            this._logger.name += " -StartEc2InstanceExportJob";
            // Create new graphql operation startEc2InstanceSnapshotExportJob
            InitMutationStartEc2InstanceSnapshotExportJob();
        }

        // This parameter set invokes a single graphql operation:
        // startRecoverDynamoDbSnapshotJob.
        internal void ProcessRecord_StartRecoverDynamoDbJob()
        {
            this._logger.name += " -StartRecoverDynamoDbJob";
            // Create new graphql operation startRecoverDynamoDbSnapshotJob
            InitMutationStartRecoverDynamoDbSnapshotJob();
        }

        // This parameter set invokes a single graphql operation:
        // startRecoverS3SnapshotJob.
        internal void ProcessRecord_StartRecoverS3Job()
        {
            this._logger.name += " -StartRecoverS3Job";
            // Create new graphql operation startRecoverS3SnapshotJob
            InitMutationStartRecoverS3SnapshotJob();
        }

        // This parameter set invokes a single graphql operation:
        // takeCloudDirectSnapshot.
        internal void ProcessRecord_TakeCloudDirect()
        {
            this._logger.name += " -TakeCloudDirect";
            // Create new graphql operation takeCloudDirectSnapshot
            InitMutationTakeCloudDirectSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // takeOktaOnDemandSnapshot.
        internal void ProcessRecord_TakeOktaOnDemand()
        {
            this._logger.name += " -TakeOktaOnDemand";
            // Create new graphql operation takeOktaOnDemandSnapshot
            InitMutationTakeOktaOnDemandSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // takeOnDemandSnapshot.
        internal void ProcessRecord_TakeOnDemand()
        {
            this._logger.name += " -TakeOnDemand";
            // Create new graphql operation takeOnDemandSnapshot
            InitMutationTakeOnDemandSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // takeOnDemandSaasSnapshot.
        internal void ProcessRecord_TakeOnDemandSaas()
        {
            this._logger.name += " -TakeOnDemandSaas";
            // Create new graphql operation takeOnDemandSaasSnapshot
            InitMutationTakeOnDemandSaasSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // takeOnDemandSnapshotSync.
        internal void ProcessRecord_TakeOnDemandSync()
        {
            this._logger.name += " -TakeOnDemandSync";
            // Create new graphql operation takeOnDemandSnapshotSync
            InitMutationTakeOnDemandSnapshotSync();
        }

        // This parameter set invokes a single graphql operation:
        // takeSaasOnDemandSnapshot.
        internal void ProcessRecord_TakeSaasOnDemand()
        {
            this._logger.name += " -TakeSaasOnDemand";
            // Create new graphql operation takeSaasOnDemandSnapshot
            InitMutationTakeSaasOnDemandSnapshot();
        }

        // This parameter set invokes a single graphql operation:
        // uploadDatabaseSnapshotToBlobstore.
        internal void ProcessRecord_UploadDatabaseToBlobstore()
        {
            this._logger.name += " -UploadDatabaseToBlobstore";
            // Create new graphql operation uploadDatabaseSnapshotToBlobstore
            InitMutationUploadDatabaseSnapshotToBlobstore();
        }

        // This parameter set invokes a single graphql operation:
        // uploadSnapshotOnDemand.
        internal void ProcessRecord_UploadOnDemand()
        {
            this._logger.name += " -UploadOnDemand";
            // Create new graphql operation uploadSnapshotOnDemand
            InitMutationUploadSnapshotOnDemand();
        }


        // Create new GraphQL Mutation:
        // batchQuarantineSnapshot(input: BatchQuarantineSnapshotInput!): BatchQuarantineSnapshotReply!
        internal void InitMutationBatchQuarantineSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "BatchQuarantineSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationBatchQuarantineSnapshot",
                "($input: BatchQuarantineSnapshotInput!)",
                "BatchQuarantineSnapshotReply",
                Mutation.BatchQuarantineSnapshot,
                Mutation.BatchQuarantineSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	quarantineSpecs = @(
		@{
			# REQUIRED
			snapshotId = $someString
			# REQUIRED
			filesDetails = @(
				@{
					# REQUIRED
					fileName = $someString
				}
			)
		}
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // batchReleaseFromQuarantineSnapshot(input: BatchReleaseFromQuarantineSnapshotInput!): BatchReleaseFromQuarantineSnapshotReply!
        internal void InitMutationBatchReleaseFromQuarantineSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "BatchReleaseFromQuarantineSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationBatchReleaseFromQuarantineSnapshot",
                "($input: BatchReleaseFromQuarantineSnapshotInput!)",
                "BatchReleaseFromQuarantineSnapshotReply",
                Mutation.BatchReleaseFromQuarantineSnapshot,
                Mutation.BatchReleaseFromQuarantineSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	quarantineSpecs = @(
		@{
			# REQUIRED
			snapshotId = $someString
			# REQUIRED
			filesDetails = @(
				@{
					# REQUIRED
					fileName = $someString
				}
			)
		}
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // bulkTierExistingSnapshots(input: BulkTierExistingSnapshotsInput!): AsyncRequestStatus!
        internal void InitMutationBulkTierExistingSnapshots()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "BulkTierExistingSnapshotsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationBulkTierExistingSnapshots",
                "($input: BulkTierExistingSnapshotsInput!)",
                "AsyncRequestStatus",
                Mutation.BulkTierExistingSnapshots,
                Mutation.BulkTierExistingSnapshotsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	objectTierInfo = @{
		# OPTIONAL
		locationId = $someString
		# REQUIRED
		objectIds = @(
			$someString
		)
	}
	# REQUIRED
	clusterUuid = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createDomainControllerSnapshot(input: CreateDomainControllerSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationCreateDomainControllerSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateDomainControllerSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateDomainControllerSnapshot",
                "($input: CreateDomainControllerSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.CreateDomainControllerSnapshot,
                Mutation.CreateDomainControllerSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	config = @{
		# OPTIONAL
		slaId = $someString
	}
	# REQUIRED
	id = $someString
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createDownloadSnapshotForVolumeGroup(input: CreateDownloadSnapshotForVolumeGroupInput!): AsyncRequestStatus!
        internal void InitMutationCreateDownloadSnapshotForVolumeGroup()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateDownloadSnapshotForVolumeGroupInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateDownloadSnapshotForVolumeGroup",
                "($input: CreateDownloadSnapshotForVolumeGroupInput!)",
                "AsyncRequestStatus",
                Mutation.CreateDownloadSnapshotForVolumeGroup,
                Mutation.CreateDownloadSnapshotForVolumeGroupFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createFilesetSnapshot(input: CreateFilesetSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationCreateFilesetSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateFilesetSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateFilesetSnapshot",
                "($input: CreateFilesetSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.CreateFilesetSnapshot,
                Mutation.CreateFilesetSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	config = @{
		# OPTIONAL
		slaId = $someString
	}
	# REQUIRED
	id = $someString
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createOnDemandMysqldbInstanceSnapshot(input: CreateOnDemandMysqldbInstanceSnapshotV2Input!): AsyncRequestStatus!
        internal void InitMutationCreateOnDemandMysqldbInstanceSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateOnDemandMysqldbInstanceSnapshotV2Input!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateOnDemandMysqldbInstanceSnapshot",
                "($input: CreateOnDemandMysqldbInstanceSnapshotV2Input!)",
                "AsyncRequestStatus",
                Mutation.CreateOnDemandMysqldbInstanceSnapshot,
                Mutation.CreateOnDemandMysqldbInstanceSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# OPTIONAL
	config = @{
		# OPTIONAL
		baseOnDemandSnapshotConfig = @{
			# OPTIONAL
			slaId = $someString
		}
		# OPTIONAL
		snapshotType = $someMysqldbOnDemandSnapshotConfigSnapshotType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.MysqldbOnDemandSnapshotConfigSnapshotType]) for enum values.
	}
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createPureStorageProtectionGroupSnapshot(input: CreatePureStorageProtectionGroupSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationCreatePureStorageProtectionGroupSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreatePureStorageProtectionGroupSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreatePureStorageProtectionGroupSnapshot",
                "($input: CreatePureStorageProtectionGroupSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.CreatePureStorageProtectionGroupSnapshot,
                Mutation.CreatePureStorageProtectionGroupSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# OPTIONAL
	config = @{
		# OPTIONAL
		slaId = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // createVappSnapshots(input: CreateVappSnapshotsInput!): CreateVappSnapshotsReply!
        internal void InitMutationCreateVappSnapshots()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateVappSnapshotsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateVappSnapshots",
                "($input: CreateVappSnapshotsInput!)",
                "CreateVappSnapshotsReply",
                Mutation.CreateVappSnapshots,
                Mutation.CreateVappSnapshotsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	inputs = @(
		@{
			# REQUIRED
			config = @{
				# OPTIONAL
				slaId = $someString
			}
			# REQUIRED
			id = $someString
		}
	)
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteCloudWorkloadSnapshot(input: DeleteCloudWorkloadSnapshotInput!): Boolean!
        internal void InitMutationDeleteCloudWorkloadSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteCloudWorkloadSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteCloudWorkloadSnapshot",
                "($input: DeleteCloudWorkloadSnapshotInput!)",
                "System.Boolean",
                Mutation.DeleteCloudWorkloadSnapshot,
                Mutation.DeleteCloudWorkloadSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	snapshotId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteFilesetSnapshots(input: DeleteFilesetSnapshotsInput!): ResponseSuccess!
        internal void InitMutationDeleteFilesetSnapshots()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteFilesetSnapshotsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteFilesetSnapshots",
                "($input: DeleteFilesetSnapshotsInput!)",
                "ResponseSuccess",
                Mutation.DeleteFilesetSnapshots,
                Mutation.DeleteFilesetSnapshotsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	clusterUuid = $someString
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteOktaSnapshot(input: DeleteOktaSnapshotInput!): Void
        internal void InitMutationDeleteOktaSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteOktaSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteOktaSnapshot",
                "($input: DeleteOktaSnapshotInput!)",
                "System.String",
                Mutation.DeleteOktaSnapshot,
                Mutation.DeleteOktaSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	snapshotId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteUnmanagedSnapshots(input: DeleteUnmanagedSnapshotsInput!): RequestSuccess!
        internal void InitMutationDeleteUnmanagedSnapshots()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteUnmanagedSnapshotsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteUnmanagedSnapshots",
                "($input: DeleteUnmanagedSnapshotsInput!)",
                "RequestSuccess",
                Mutation.DeleteUnmanagedSnapshots,
                Mutation.DeleteUnmanagedSnapshotsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	snapshotIds = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteSnapshots(input: DeleteSnapshotsInput!): Void
        internal void InitMutationDeleteSnapshots()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteSnapshotsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteSnapshots",
                "($input: DeleteSnapshotsInput!)",
                "System.String",
                Mutation.DeleteSnapshots,
                Mutation.DeleteSnapshotsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	snapshotIds = @(
		$someString
	)
	# REQUIRED
	locationIds = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteSnapshotsOfObjects(input: DeleteSnapshotsOfObjectsInput!): Void
        internal void InitMutationDeleteSnapshotsOfObjects()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteSnapshotsOfObjectsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteSnapshotsOfObjects",
                "($input: DeleteSnapshotsOfObjectsInput!)",
                "System.String",
                Mutation.DeleteSnapshotsOfObjects,
                Mutation.DeleteSnapshotsOfObjectsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	objectIds = @(
		$someString
	)
	# REQUIRED
	locationIds = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // deleteSnapshotsOfUnmanagedObjects(input: DeleteSnapshotsOfUnmanagedObjectsInput!): RequestSuccess!
        internal void InitMutationDeleteSnapshotsOfUnmanagedObjects()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "DeleteSnapshotsOfUnmanagedObjectsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationDeleteSnapshotsOfUnmanagedObjects",
                "($input: DeleteSnapshotsOfUnmanagedObjectsInput!)",
                "RequestSuccess",
                Mutation.DeleteSnapshotsOfUnmanagedObjects,
                Mutation.DeleteSnapshotsOfUnmanagedObjectsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	objectIds = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // exportFusionComputeSnapshot(input: ExportFusionComputeSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationExportFusionComputeSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ExportFusionComputeSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationExportFusionComputeSnapshot",
                "($input: ExportFusionComputeSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.ExportFusionComputeSnapshot,
                Mutation.ExportFusionComputeSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		targetHostId = $someString
		# REQUIRED
		snapshotId = $someString
		# OPTIONAL
		targetClusterId = $someString
		# OPTIONAL
		shouldPowerOn = $someBoolean
		# OPTIONAL
		targetDatastoreId = $someString
		# OPTIONAL
		diskToDatastoreMap = @(
			@{
				# REQUIRED
				datastoreId = $someString
				# REQUIRED
				diskId = $someString
			}
		)
		# OPTIONAL
		recoveredVmName = $someString
		# OPTIONAL
		networkToNicMap = @(
			@{
				# REQUIRED
				nicId = $someString
				# REQUIRED
				networkId = $someString
			}
		)
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // exportProxmoxVmSnapshot(input: ExportProxmoxVmSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationExportProxmoxVmSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ExportProxmoxVmSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationExportProxmoxVmSnapshot",
                "($input: ExportProxmoxVmSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.ExportProxmoxVmSnapshot,
                Mutation.ExportProxmoxVmSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		vmId = $someInt
		# OPTIONAL
		shouldDisconnectNetwork = $someBoolean
		# OPTIONAL
		powerOn = $someBoolean
		# OPTIONAL
		storageId = $someString
		# OPTIONAL
		diskToStorageMap = @(
			@{
				# REQUIRED
				storageId = $someString
				# REQUIRED
				diskId = $someString
			}
		)
		# REQUIRED
		snapshotId = $someString
		# OPTIONAL
		shouldRestoreFirewallConfig = $someBoolean
		# REQUIRED
		nodeId = $someString
		# OPTIONAL
		nicNetworkMappings = @(
			@{
				# REQUIRED
				nicKey = $someString
				# REQUIRED
				networkId = $someString
			}
		)
		# REQUIRED
		networkId = $someString
		# OPTIONAL
		shouldPreserveMacAddress = $someBoolean
		# OPTIONAL
		shouldRestoreDiskSettings = $someBoolean
		# OPTIONAL
		vmName = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // exportPureStorageProtectionGroupSnapshot(input: ExportPureStorageProtectionGroupSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationExportPureStorageProtectionGroupSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ExportPureStorageProtectionGroupSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationExportPureStorageProtectionGroupSnapshot",
                "($input: ExportPureStorageProtectionGroupSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.ExportPureStorageProtectionGroupSnapshot,
                Mutation.ExportPureStorageProtectionGroupSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# REQUIRED
		arrayId = $someString
		# OPTIONAL
		protectionGroupName = $someString
		# OPTIONAL
		snapshotVolumeIds = @(
			$someString
		)
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // filesetDownloadSnapshotFiles(input: FilesetDownloadSnapshotFilesInput!): AsyncRequestStatus!
        internal void InitMutationFilesetDownloadSnapshotFiles()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "FilesetDownloadSnapshotFilesInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationFilesetDownloadSnapshotFiles",
                "($input: FilesetDownloadSnapshotFilesInput!)",
                "AsyncRequestStatus",
                Mutation.FilesetDownloadSnapshotFiles,
                Mutation.FilesetDownloadSnapshotFilesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# REQUIRED
		sourceDirs = @(
			$someString
		)
		# OPTIONAL
		legalHoldDownloadConfig = @{
			# REQUIRED
			isLegalHoldDownload = $someBoolean
		}
		# OPTIONAL
		shouldUseStrongEncryption = $someBoolean
		# OPTIONAL
		zipPassword = $someString
	}
	# OPTIONAL
	deltaTypeFilter = @(
		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
	)
	# OPTIONAL
	nextSnapshotFid = $someString
	# OPTIONAL
	userNote = $someString
	# OPTIONAL
	zipPassword = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // filesetExportSnapshotFiles(input: FilesetExportSnapshotFilesInput!): AsyncRequestStatus!
        internal void InitMutationFilesetExportSnapshotFiles()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "FilesetExportSnapshotFilesInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationFilesetExportSnapshotFiles",
                "($input: FilesetExportSnapshotFilesInput!)",
                "AsyncRequestStatus",
                Mutation.FilesetExportSnapshotFiles,
                Mutation.FilesetExportSnapshotFilesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	config = @{
		# REQUIRED
		exportPathPairs = @(
			@{
				# OPTIONAL
				exportPathPair = @{
					# REQUIRED
					dstPath = $someString
					# REQUIRED
					srcPath = $someString
				}
			}
		)
		# OPTIONAL
		hostId = $someString
		# OPTIONAL
		ignoreErrors = $someBoolean
		# OPTIONAL
		shareId = $someString
		# OPTIONAL
		excludePaths = @(
			$someString
		)
		# OPTIONAL
		recoveryPurpose = $someFilesetExportFilesJobConfigRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.FilesetExportFilesJobConfigRecoveryPurpose]) for enum values.
		# OPTIONAL
		shouldRecreateDirectoryStructure = $someBoolean
		# OPTIONAL
		postRestoreScript = $someString
		# OPTIONAL
		shouldRestoreOnlyAcls = $someBoolean
	}
	# REQUIRED
	id = $someString
	# REQUIRED
	osType = $someGuestOsType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GuestOsType]) for enum values.
	# REQUIRED
	shareType = $someShareTypeEnum # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ShareTypeEnum]) for enum values.
	# OPTIONAL
	deltaTypeFilter = @(
		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
	)
	# OPTIONAL
	nextSnapshotFid = $someString
	# OPTIONAL
	recoveryPurpose = $someRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryPurpose]) for enum values.
}"
            );
        }

        // Create new GraphQL Mutation:
        // recoverGlueIcebergTableSnapshot(input: RecoverGlueIcebergTableSnapshotInput!): RecoverGlueIcebergTableSnapshotReply!
        internal void InitMutationRecoverGlueIcebergTableSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RecoverGlueIcebergTableSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRecoverGlueIcebergTableSnapshot",
                "($input: RecoverGlueIcebergTableSnapshotInput!)",
                "RecoverGlueIcebergTableSnapshotReply",
                Mutation.RecoverGlueIcebergTableSnapshot,
                Mutation.RecoverGlueIcebergTableSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	sourceTableId = $someString
	# OPTIONAL
	snapshotId = $someString
	# OPTIONAL
	inPlace = @{
		# OPTIONAL
		branchName = $someString
	}
	# OPTIONAL
	exportToExistingTable = @{
		# REQUIRED
		destTableId = $someString
	}
	# OPTIONAL
	exportToNewTable = @{
		# REQUIRED
		destDatabaseId = $someString
		# REQUIRED
		tableName = $someString
		# REQUIRED
		tableDataLocation = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // recoverS3TablesIcebergTableSnapshot(input: RecoverS3TablesIcebergTableSnapshotInput!): RecoverS3TablesIcebergTableSnapshotReply!
        internal void InitMutationRecoverS3TablesIcebergTableSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RecoverS3TablesIcebergTableSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRecoverS3TablesIcebergTableSnapshot",
                "($input: RecoverS3TablesIcebergTableSnapshotInput!)",
                "RecoverS3TablesIcebergTableSnapshotReply",
                Mutation.RecoverS3TablesIcebergTableSnapshot,
                Mutation.RecoverS3TablesIcebergTableSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	sourceTableId = $someString
	# OPTIONAL
	snapshotId = $someString
	# OPTIONAL
	inPlace = @{
		# OPTIONAL
		branchName = $someString
	}
	# OPTIONAL
	exportToExistingTable = @{
		# REQUIRED
		destTableId = $someString
	}
	# OPTIONAL
	exportToNewTable = @{
		# REQUIRED
		destTableBucketId = $someString
		# REQUIRED
		destNamespaceId = $someString
		# REQUIRED
		destTableName = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // requestPureStorageProtectionGroupForceFullSnapshot(input: RequestPureStorageProtectionGroupForceFullSnapshotInput!): RequestPureStorageProtectionGroupForceFullSnapshotReply!
        internal void InitMutationRequestPureStorageProtectionGroupForceFullSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RequestPureStorageProtectionGroupForceFullSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRequestPureStorageProtectionGroupForceFullSnapshot",
                "($input: RequestPureStorageProtectionGroupForceFullSnapshotInput!)",
                "RequestPureStorageProtectionGroupForceFullSnapshotReply",
                Mutation.RequestPureStorageProtectionGroupForceFullSnapshot,
                Mutation.RequestPureStorageProtectionGroupForceFullSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	forceFullRequest = @{
		# OPTIONAL
		volumeInfos = @(
			@{
				# REQUIRED
				volumeId = $someString
				# OPTIONAL
				shouldDedupe = $someBoolean
			}
		)
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreDomainControllerSnapshot(input: RestoreDomainControllerSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationRestoreDomainControllerSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreDomainControllerSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreDomainControllerSnapshot",
                "($input: RestoreDomainControllerSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.RestoreDomainControllerSnapshot,
                Mutation.RestoreDomainControllerSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	config = @{
		# REQUIRED
		domainControllerRestoreConfigs = @(
			@{
				# OPTIONAL
				hostId = $someString
				# REQUIRED
				snapshotId = $someString
				# OPTIONAL
				recoveryMethod = $someRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryMethod]) for enum values.
				# OPTIONAL
				dsrmAdminPassword = $someString
			}
		)
		# REQUIRED
		shouldPerformAuthoritativeAdObjectsRestore = $someBoolean
		# REQUIRED
		shouldPerformAuthoritativeSysvolRestore = $someBoolean
		# OPTIONAL
		snapshotForAuthoritativeRestore = $someString
		# OPTIONAL
		networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreFilesFromFusionComputeSnapshot(input: RestoreFilesFromFusionComputeSnapshotInput!): AsyncRequestStatus!
        internal void InitMutationRestoreFilesFromFusionComputeSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreFilesFromFusionComputeSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreFilesFromFusionComputeSnapshot",
                "($input: RestoreFilesFromFusionComputeSnapshotInput!)",
                "AsyncRequestStatus",
                Mutation.RestoreFilesFromFusionComputeSnapshot,
                Mutation.RestoreFilesFromFusionComputeSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# REQUIRED
		restoreConfig = @(
			@{
				# REQUIRED
				path = $someString
				# REQUIRED
				restorePath = $someString
			}
		)
		# OPTIONAL
		targetVmId = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreOpenstackVmSnapshotFiles(input: RestoreOpenstackVmSnapshotFilesInput!): AsyncRequestStatus!
        internal void InitMutationRestoreOpenstackVmSnapshotFiles()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreOpenstackVmSnapshotFilesInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreOpenstackVmSnapshotFiles",
                "($input: RestoreOpenstackVmSnapshotFilesInput!)",
                "AsyncRequestStatus",
                Mutation.RestoreOpenstackVmSnapshotFiles,
                Mutation.RestoreOpenstackVmSnapshotFilesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# REQUIRED
		restoreConfig = @(
			@{
				# REQUIRED
				path = $someString
				# REQUIRED
				restorePath = $someString
			}
		)
		# OPTIONAL
		targetVmId = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreVolumeGroupSnapshotFiles(input: RestoreVolumeGroupSnapshotFilesInput!): AsyncRequestStatus!
        internal void InitMutationRestoreVolumeGroupSnapshotFiles()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreVolumeGroupSnapshotFilesInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreVolumeGroupSnapshotFiles",
                "($input: RestoreVolumeGroupSnapshotFilesInput!)",
                "AsyncRequestStatus",
                Mutation.RestoreVolumeGroupSnapshotFiles,
                Mutation.RestoreVolumeGroupSnapshotFilesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# REQUIRED
		restoreConfigs = @(
			@{
				# REQUIRED
				path = $someString
				# REQUIRED
				restorePath = $someString
			}
		)
		# OPTIONAL
		targetHostId = $someString
		# OPTIONAL
		shouldIgnoreError = $someBoolean
	}
	# OPTIONAL
	deltaTypeFilter = @(
		$someDeltaType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DeltaType]) for enum values.
	)
	# OPTIONAL
	nextSnapshotFid = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // startEc2InstanceSnapshotExportJob(input: StartEc2InstanceSnapshotExportJobInput!): AsyncJobStatus!
        internal void InitMutationStartEc2InstanceSnapshotExportJob()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "StartEc2InstanceSnapshotExportJobInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationStartEc2InstanceSnapshotExportJob",
                "($input: StartEc2InstanceSnapshotExportJobInput!)",
                "AsyncJobStatus",
                Mutation.StartEc2InstanceSnapshotExportJob,
                Mutation.StartEc2InstanceSnapshotExportJobFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	snapshotId = $someString
	# REQUIRED
	destinationAwsAccountRubrikId = $someString
	# OPTIONAL
	instanceType = $someAwsNativeEc2InstanceType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeEc2InstanceType]) for enum values.
	# OPTIONAL
	ec2InstanceType = $someString
	# REQUIRED
	instanceName = $someString
	# REQUIRED
	securityGroupIds = @(
		$someString
	)
	# REQUIRED
	subnetId = $someString
	# REQUIRED
	destinationRegionId = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
	# REQUIRED
	shouldCopyTags = $someBoolean
	# OPTIONAL
	kmsKeyId = $someString
	# OPTIONAL
	sshKeyPairName = $someString
	# OPTIONAL
	exportInstanceInPoweredOffState = $someBoolean
	# OPTIONAL
	snapshotType = $someSnapshotType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SnapshotType]) for enum values.
	# OPTIONAL
	amiId = $someString
	# OPTIONAL
	iamInstanceProfileArn = $someString
	# OPTIONAL
	archivedSnapshotId = $someString
	# OPTIONAL
	dedicatedHostId = $someString
	# OPTIONAL
	placement = @{
		# REQUIRED
		tenancyType = $someAwsInstanceTenancyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsInstanceTenancyType]) for enum values.
		# OPTIONAL
		hostId = $someString
		# OPTIONAL
		hostResourceGroupArn = $someString
	}
	# OPTIONAL
	shouldResurrectSnapshot = $someBoolean
	# OPTIONAL
	retrievalTier = $someAwsRetrievalTier # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsRetrievalTier]) for enum values.
	# OPTIONAL
	recoveryPurpose = $someRecoveryPurpose # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryPurpose]) for enum values.
	# OPTIONAL
	surgicalRecoveryConfig = @{
		# OPTIONAL
		quarantinedFiles = @{
			# OPTIONAL
			shouldSkipCleanVersionRecovery = $someBoolean
			# OPTIONAL
			skippedFilePaths = @(
				$someString
			)
		}
		# OPTIONAL
		encryptedFiles = @{
			# OPTIONAL
			shouldRecoverCleanVersions = $someBoolean
			# OPTIONAL
			excludedExtensions = @(
				$someString
			)
		}
	}
	# OPTIONAL
	customTags = @{
		# REQUIRED
		tagList = @(
			@{
				# REQUIRED
				key = $someString
				# REQUIRED
				value = $someString
			}
		)
	}
	# OPTIONAL
	recoveryVolumeIds = @(
		$someString
	)
	# OPTIONAL
	amiAccountId = $someString
	# OPTIONAL
	amiRegionId = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
	# OPTIONAL
	instanceProperties = @{
		# OPTIONAL
		imdsHttpTokens = $someEc2HttpTokensState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2HttpTokensState]) for enum values.
		# OPTIONAL
		imdsHttpEndpoint = $someEc2InstanceMetadataEndpointState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2InstanceMetadataEndpointState]) for enum values.
		# OPTIONAL
		imdsHttpPutResponseHopLimit = $someInt
		# OPTIONAL
		imdsInstanceMetadataTags = $someEc2InstanceMetadataTagsState # Call [Enum]::GetValues([RubrikSecurityCloud.Types.Ec2InstanceMetadataTagsState]) for enum values.
		# OPTIONAL
		terminationProtection = $someBoolean
		# OPTIONAL
		detailedMonitoring = $someBoolean
		# OPTIONAL
		volumes = @(
			@{
				# REQUIRED
				devicePath = $someString
				# OPTIONAL
				sourceVolumeNativeId = $someString
				# OPTIONAL
				deleteOnTermination = $someBoolean
			}
		)
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // startRecoverDynamoDbSnapshotJob(input: StartRecoverDynamoDBSnapshotJobInput!): AsyncJobStatus!
        internal void InitMutationStartRecoverDynamoDbSnapshotJob()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "StartRecoverDynamoDBSnapshotJobInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationStartRecoverDynamoDbSnapshotJob",
                "($input: StartRecoverDynamoDBSnapshotJobInput!)",
                "AsyncJobStatus",
                Mutation.StartRecoverDynamoDbSnapshotJob,
                Mutation.StartRecoverDynamoDbSnapshotJobFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadId = $someString
	# OPTIONAL
	snapshotId = $someString
	# OPTIONAL
	recoveryDate = $someDateTime
	# OPTIONAL
	targetAwsAccountRubrikId = $someString
	# REQUIRED
	destinationRegion = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
	# OPTIONAL
	maxRecoveryWcus = $someInt
	# REQUIRED
	recoveredTableName = $someString
	# OPTIONAL
	exportTags = $someBoolean
	# REQUIRED
	includeSecondaryIndexes = $someBoolean
	# OPTIONAL
	kmsKeyId = $someString
	# OPTIONAL
	preferRecoveryFromArchivedCopy = $someBoolean
	# OPTIONAL
	retrievalTier = $someAwsRetrievalTier # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsRetrievalTier]) for enum values.
	# OPTIONAL
	restoreDestination = $someDynamoDbRestoreDestination # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbRestoreDestination]) for enum values.
	# OPTIONAL
	search = @{
		# REQUIRED
		partitionKeyValues = @(
			$someString
		)
		# OPTIONAL
		filters = @(
			@{
				# OPTIONAL
				fieldName = $someString
				# OPTIONAL
				operator = $someCloudNativeSearchOperator # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudNativeSearchOperator]) for enum values.
				# OPTIONAL
				values = @(
					$someString
				)
			}
		)
	}
	# OPTIONAL
	overwrite = @{
		# REQUIRED
		mode = $someDynamoDbOverwriteMode # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbOverwriteMode]) for enum values.
		# OPTIONAL
		conditionalTimestampField = $someString
		# OPTIONAL
		conditionalTimestampValue = $someDateTime
	}
	# OPTIONAL
	ttl = @{
		# REQUIRED
		handling = $someDynamoDbTtlHandling # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DynamoDbTtlHandling]) for enum values.
		# OPTIONAL
		customExpiry = $someDateTime
	}
	# OPTIONAL
	customAttribute = @{
		# REQUIRED
		name = $someString
		# REQUIRED
		value = $someString
	}
	# OPTIONAL
	s3ExportTarget = @{
		# REQUIRED
		bucket = $someString
		# OPTIONAL
		prefix = $someString
		# OPTIONAL
		region = $someAwsNativeRegion # Call [Enum]::GetValues([RubrikSecurityCloud.Types.AwsNativeRegion]) for enum values.
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // startRecoverS3SnapshotJob(input: StartRecoverS3SnapshotJobInput!): AsyncJobStatus!
        internal void InitMutationStartRecoverS3SnapshotJob()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "StartRecoverS3SnapshotJobInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationStartRecoverS3SnapshotJob",
                "($input: StartRecoverS3SnapshotJobInput!)",
                "AsyncJobStatus",
                Mutation.StartRecoverS3SnapshotJob,
                Mutation.StartRecoverS3SnapshotJobFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadId = $someString
	# OPTIONAL
	snapshotId = $someString
	# OPTIONAL
	restoreDate = $someDateTime
	# REQUIRED
	destinationBucketArn = $someString
	# REQUIRED
	shouldRecoverFullBucket = $someBoolean
	# REQUIRED
	objectKeys = @(
		$someString
	)
	# OPTIONAL
	regexPatterns = @(
		$someString
	)
	# OPTIONAL
	targetAwsAccountRubrikId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // takeCloudDirectSnapshot(input: TakeCloudDirectSnapshotInput!): BatchAsyncRequestStatus!
        internal void InitMutationTakeCloudDirectSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "TakeCloudDirectSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeCloudDirectSnapshot",
                "($input: TakeCloudDirectSnapshotInput!)",
                "BatchAsyncRequestStatus",
                Mutation.TakeCloudDirectSnapshot,
                Mutation.TakeCloudDirectSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	objectFid = $someString
	# OPTIONAL
	slaId = $someString
	# OPTIONAL
	exclusions = @(
		@{
			# OPTIONAL
			path = $someString
			# OPTIONAL
			pattern = $someString
		}
	)
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // takeOktaOnDemandSnapshot(tenandIds: [UUID!]!, slaId: String): BatchAsyncJobStatus!
        internal void InitMutationTakeOktaOnDemandSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("tenandIds", "[UUID!]!"),
                Tuple.Create("slaId", "String"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeOktaOnDemandSnapshot",
                "($tenandIds: [UUID!]!,$slaId: String)",
                "BatchAsyncJobStatus",
                Mutation.TakeOktaOnDemandSnapshot,
                Mutation.TakeOktaOnDemandSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.tenandIds = @(
	$someString
)
# OPTIONAL
$query.Var.slaId = $someString"
            );
        }

        // Create new GraphQL Mutation:
        // takeOnDemandSnapshot(input: TakeOnDemandSnapshotInput!): TakeOnDemandSnapshotReply!
        internal void InitMutationTakeOnDemandSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "TakeOnDemandSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeOnDemandSnapshot",
                "($input: TakeOnDemandSnapshotInput!)",
                "TakeOnDemandSnapshotReply",
                Mutation.TakeOnDemandSnapshot,
                Mutation.TakeOnDemandSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadIds = @(
		$someString
	)
	# REQUIRED
	slaId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // takeOnDemandSaasSnapshot(input: TakeOnDemandSaasSnapshotInput!): TakeOnDemandSaasSnapshotReply!
        internal void InitMutationTakeOnDemandSaasSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "TakeOnDemandSaasSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeOnDemandSaasSnapshot",
                "($input: TakeOnDemandSaasSnapshotInput!)",
                "TakeOnDemandSaasSnapshotReply",
                Mutation.TakeOnDemandSaasSnapshot,
                Mutation.TakeOnDemandSaasSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadIds = @(
		$someString
	)
	# REQUIRED
	saasAppType = $someSaasApplicationType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SaasApplicationType]) for enum values.
	# OPTIONAL
	slaId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // takeOnDemandSnapshotSync(input: TakeOnDemandSnapshotSyncInput!): TakeOnDemandSnapshotSyncReply!
        internal void InitMutationTakeOnDemandSnapshotSync()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "TakeOnDemandSnapshotSyncInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeOnDemandSnapshotSync",
                "($input: TakeOnDemandSnapshotSyncInput!)",
                "TakeOnDemandSnapshotSyncReply",
                Mutation.TakeOnDemandSnapshotSync,
                Mutation.TakeOnDemandSnapshotSyncFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadIds = @(
		$someString
	)
	# OPTIONAL
	slaId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // takeSaasOnDemandSnapshot(input: TakeSaasOnDemandSnapshotInput!): BatchAsyncJobStatus!
        internal void InitMutationTakeSaasOnDemandSnapshot()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "TakeSaasOnDemandSnapshotInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationTakeSaasOnDemandSnapshot",
                "($input: TakeSaasOnDemandSnapshotInput!)",
                "BatchAsyncJobStatus",
                Mutation.TakeSaasOnDemandSnapshot,
                Mutation.TakeSaasOnDemandSnapshotFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	workloadIds = @(
		$someString
	)
	# REQUIRED
	saasAppType = $someSaasAppType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SaasAppType]) for enum values.
}"
            );
        }

        // Create new GraphQL Mutation:
        // uploadDatabaseSnapshotToBlobstore(input: UploadDatabaseSnapshotToBlobstoreInput!): AsyncJobStatus!
        internal void InitMutationUploadDatabaseSnapshotToBlobstore()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "UploadDatabaseSnapshotToBlobstoreInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationUploadDatabaseSnapshotToBlobstore",
                "($input: UploadDatabaseSnapshotToBlobstoreInput!)",
                "AsyncJobStatus",
                Mutation.UploadDatabaseSnapshotToBlobstore,
                Mutation.UploadDatabaseSnapshotToBlobstoreFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	snapshotId = $someString
	# OPTIONAL
	targetStorageAccountConfigInput = @{
		# REQUIRED
		subscriptionCloudAccountId = $someString
		# REQUIRED
		resourceGroupName = $someString
		# REQUIRED
		storageAccountName = $someString
		# OPTIONAL
		tags = @{
			# REQUIRED
			tagList = @(
				@{
					# REQUIRED
					key = $someString
					# REQUIRED
					value = $someString
				}
			)
		}
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // uploadSnapshotOnDemand(input: UploadSnapshotOnDemandInput!): UploadSnapshotOnDemandReply!
        internal void InitMutationUploadSnapshotOnDemand()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "UploadSnapshotOnDemandInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationUploadSnapshotOnDemand",
                "($input: UploadSnapshotOnDemandInput!)",
                "UploadSnapshotOnDemandReply",
                Mutation.UploadSnapshotOnDemand,
                Mutation.UploadSnapshotOnDemandFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	snapshotId = $someString
	# OPTIONAL
	slaId = $someString
	# OPTIONAL
	priority = $someUploadSnapshotOnDemandPriority # Call [Enum]::GetValues([RubrikSecurityCloud.Types.UploadSnapshotOnDemandPriority]) for enum values.
}"
            );
        }


    } // class New_RscMutationSnapshot
}