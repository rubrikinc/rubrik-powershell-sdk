// New-RscMutationActiveDirectory.cs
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
    /// Create a new RscQuery object for any of the 11
    /// operations in the 'Active Directory' API domain:
    /// AcknowledgeForestRestoreFailedHealthChecks, CancelForestRestore, CreateDownloadFilesJob, CreateLiveMount, CreateUnmount, ModifyLiveMount, RestoreForest, RestoreForestV2, RestoreObjects, RunForestRestoreFailedHealthChecks, or StartSnapshotComparison.
    /// </summary>
    /// <description>
    /// New-RscMutationActiveDirectory creates a new
    /// mutation object for operations
    /// in the 'Active Directory' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 11 operations
    /// in the 'Active Directory' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: AcknowledgeForestRestoreFailedHealthChecks, CancelForestRestore, CreateDownloadFilesJob, CreateLiveMount, CreateUnmount, ModifyLiveMount, RestoreForest, RestoreForestV2, RestoreObjects, RunForestRestoreFailedHealthChecks, or StartSnapshotComparison.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscMutationActiveDirectory -AcknowledgeForestRestoreFailedHealthChecks).Info().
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
    /// (New-RscMutationActiveDirectory -AcknowledgeForestRestoreFailedHealthChecks).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the AcknowledgeForestRestoreFailedHealthChecks operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: AcknowledgeForestRestoreFailedHealthChecks
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation AcknowledgeForestRestoreFailedHealthChecks
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	taskchainUuid = $someString
    /// 	# OPTIONAL
    /// 	promoteHosts = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			hostId = $someString
    /// 			# OPTIONAL
    /// 			steps = @(
    /// 				$someForestRecoveryStep # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ForestRecoveryStep]) for enum values.
    /// 			)
    /// 		}
    /// 	)
    /// 	# OPTIONAL
    /// 	forestRestores = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			dcId = $someString
    /// 			# OPTIONAL
    /// 			steps = @(
    /// 				$someForestRecoveryStep # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ForestRecoveryStep]) for enum values.
    /// 			)
    /// 		}
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CancelForestRestore operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: CancelForestRestore
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation CancelForestRestore
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	jobInstanceId = $someString
    /// 	# OPTIONAL
    /// 	eventSeriesId = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: StopJobInstanceReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CreateDownloadFilesJob operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: CreateDownloadFilesJob
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation CreateDownloadFilesJob
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		shouldUseStrongEncryption = $someBoolean
    /// 		# OPTIONAL
    /// 		zipPassword = $someString
    /// 		# REQUIRED
    /// 		paths = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		legalHoldDownloadConfig = @{
    /// 			# REQUIRED
    /// 			isLegalHoldDownload = $someBoolean
    /// 		}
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
    /// Runs the CreateLiveMount operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: CreateLiveMount
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation CreateLiveMount
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		validUsers = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		validIps = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		mountExpiryInMinutes = $someInt
    /// 		# OPTIONAL
    /// 		domainControllerId = $someString
    /// 		# OPTIONAL
    /// 		password = $someString
    /// 		# OPTIONAL
    /// 		shouldBeWritable = $someBoolean
    /// 		# OPTIONAL
    /// 		domainName = $someString
    /// 		# OPTIONAL
    /// 		subnet = $someString
    /// 		# OPTIONAL
    /// 		shouldMountVhdx = $someBoolean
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
    /// Runs the CreateUnmount operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: CreateUnmount
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation CreateUnmount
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
    /// Runs the ModifyLiveMount operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: ModifyLiveMount
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation ModifyLiveMount
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		validIps = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		password = $someString
    /// 		# OPTIONAL
    /// 		subnet = $someString
    /// 	}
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
    /// Runs the RestoreForest operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: RestoreForest
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation RestoreForest
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	forestName = $someString
    /// 	# REQUIRED
    /// 	recoverJobConfigs = @(
    /// 		@{
    /// 			# OPTIONAL
    /// 			isRootDc = $someBoolean
    /// 			# REQUIRED
    /// 			cdmJobConfig = @{
    /// 				# OPTIONAL
    /// 				recoveryMethod = $someRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryMethod]) for enum values.
    /// 				# OPTIONAL
    /// 				clientDnsRecoveryType = $someDnsRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DnsRecoveryType]) for enum values.
    /// 				# OPTIONAL
    /// 				shouldRebuildGc = $someBoolean
    /// 				# OPTIONAL
    /// 				dsrmAdminPassword = $someString
    /// 				# OPTIONAL
    /// 				dnsDelegationConfigs = @(
    /// 					@{
    /// 						# OPTIONAL
    /// 						nameserverStaticIp = $someString
    /// 						# REQUIRED
    /// 						nameserverFqdn = $someString
    /// 						# REQUIRED
    /// 						zoneName = $someString
    /// 						# REQUIRED
    /// 						nameserverIp = $someString
    /// 					}
    /// 				)
    /// 				# OPTIONAL
    /// 				clientDnsStaticIps = @(
    /// 					$someString
    /// 				)
    /// 				# REQUIRED
    /// 				snapshotId = $someString
    /// 				# OPTIONAL
    /// 				isBmr = $someBoolean
    /// 				# OPTIONAL
    /// 				shouldCleanupUnrecoveredDcMetadata = $someBoolean
    /// 				# OPTIONAL
    /// 				trustSecret = $someString
    /// 				# OPTIONAL
    /// 				winTimeServers = @(
    /// 					$someString
    /// 				)
    /// 				# OPTIONAL
    /// 				recoveredDcInfo = @(
    /// 					@{
    /// 						# REQUIRED
    /// 						fqdn = $someString
    /// 						# REQUIRED
    /// 						domainSid = $someString
    /// 						# REQUIRED
    /// 						dcIp = $someString
    /// 						# REQUIRED
    /// 						postRestoreHostIp = $someString
    /// 						# REQUIRED
    /// 						domainName = $someString
    /// 					}
    /// 				)
    /// 				# OPTIONAL
    /// 				clientDnsIps = @(
    /// 					$someString
    /// 				)
    /// 				# OPTIONAL
    /// 				networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
    /// 				# OPTIONAL
    /// 				dcsToCleanUp = @(
    /// 					$someString
    /// 				)
    /// 				# OPTIONAL
    /// 				fsmoRoles = @(
    /// 					$someDomainControllerOperationMasterRoles # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DomainControllerOperationMasterRoles]) for enum values.
    /// 				)
    /// 				# OPTIONAL
    /// 				password = $someString
    /// 				# OPTIONAL
    /// 				unRecoveredDcInfo = @(
    /// 					@{
    /// 						# REQUIRED
    /// 						fqdn = $someString
    /// 						# REQUIRED
    /// 						domainSid = $someString
    /// 						# REQUIRED
    /// 						domainName = $someString
    /// 					}
    /// 				)
    /// 				# OPTIONAL
    /// 				hostId = $someString
    /// 				# OPTIONAL
    /// 				shouldResetKerberos = $someBoolean
    /// 				# OPTIONAL
    /// 				username = $someString
    /// 			}
    /// 		}
    /// 	)
    /// 	# REQUIRED
    /// 	promoteJobConfigs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			domainId = $someString
    /// 			# REQUIRED
    /// 			cdmJobConfig = @{
    /// 				# REQUIRED
    /// 				dsrmModeAdminPassword = $someString
    /// 				# REQUIRED
    /// 				replicationSourceDcFqdn = $someString
    /// 				# OPTIONAL
    /// 				clientDnsStaticIps = @(
    /// 					$someString
    /// 				)
    /// 				# OPTIONAL
    /// 				snapshotId = $someString
    /// 				# OPTIONAL
    /// 				dcStaticIps = $someString
    /// 				# OPTIONAL
    /// 				dcIp = $someString
    /// 				# OPTIONAL
    /// 				clientDnsIps = @(
    /// 					$someString
    /// 				)
    /// 				# REQUIRED
    /// 				password = $someString
    /// 				# REQUIRED
    /// 				hostId = $someString
    /// 				# REQUIRED
    /// 				domainName = $someString
    /// 				# REQUIRED
    /// 				username = $someString
    /// 			}
    /// 		}
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CreateOnDemandJobReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreForestV2 operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: RestoreForestV2
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation RestoreForestV2
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	forestConfig = @{
    /// 		# REQUIRED
    /// 		forestId = $someString
    /// 		# OPTIONAL
    /// 		dnsRecoveryType = $someDnsRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DnsRecoveryType]) for enum values.
    /// 		# OPTIONAL
    /// 		customDnsIps = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		shouldRebuildGc = $someBoolean
    /// 		# OPTIONAL
    /// 		shouldResetKerberos = $someBoolean
    /// 		# OPTIONAL
    /// 		winTimeServers = @(
    /// 			$someString
    /// 		)
    /// 		# OPTIONAL
    /// 		recoveryPointInTime = $someDateTime
    /// 	}
    /// 	# REQUIRED
    /// 	domainConfigs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			domainSid = $someString
    /// 			# OPTIONAL
    /// 			username = $someString
    /// 			# OPTIONAL
    /// 			password = $someString
    /// 			# OPTIONAL
    /// 			dcConfigs = @(
    /// 				@{
    /// 					# REQUIRED
    /// 					snapshotId = $someString
    /// 					# OPTIONAL
    /// 					altHostId = $someString
    /// 					# OPTIONAL
    /// 					recoveryMethod = $someDcRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DcRecoveryMethod]) for enum values.
    /// 					# OPTIONAL
    /// 					unselectedDcBehavior = $someUnselectedDcBehavior # Call [Enum]::GetValues([RubrikSecurityCloud.Types.UnselectedDcBehavior]) for enum values.
    /// 					# OPTIONAL
    /// 					networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
    /// 					# OPTIONAL
    /// 					dsrmPassword = $someString
    /// 				}
    /// 			)
    /// 			# OPTIONAL
    /// 			hostPromotionConfigs = @(
    /// 				@{
    /// 					# REQUIRED
    /// 					hostId = $someString
    /// 					# OPTIONAL
    /// 					dsrmPassword = $someString
    /// 					# OPTIONAL
    /// 					ifmSnapshotId = $someString
    /// 				}
    /// 			)
    /// 		}
    /// 	)
    /// 	# OPTIONAL
    /// 	downloadConfigs = @(
    /// 		@{
    /// 			# REQUIRED
    /// 			snapshotId = $someString
    /// 			# REQUIRED
    /// 			archivalLocationId = $someString
    /// 			# REQUIRED
    /// 			slaId = $someString
    /// 		}
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RestoreActiveDirectoryForestV2Reply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RestoreObjects operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: RestoreObjects
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation RestoreObjects
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// 	# REQUIRED
    /// 	config = @{
    /// 		# OPTIONAL
    /// 		shouldMergeLinkedAttrs = $someBoolean
    /// 		# REQUIRED
    /// 		domainControllerRecoveryObjects = @(
    /// 			@{
    /// 				# REQUIRED
    /// 				dnt = $someInt64
    /// 				# OPTIONAL
    /// 				objectType = $someActiveDirectoryObjectType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectType]) for enum values.
    /// 				# OPTIONAL
    /// 				attributes = @(
    /// 					$someString
    /// 				)
    /// 			}
    /// 		)
    /// 		# OPTIONAL
    /// 		userRestoreOptions = @{
    /// 			# OPTIONAL
    /// 			passwordOptions = $someActiveDirectoryUserPasswordRecoveryOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryUserPasswordRecoveryOption]) for enum values.
    /// 			# OPTIONAL
    /// 			shouldEnableUser = $someBoolean
    /// 			# OPTIONAL
    /// 			shouldChangePassword = $someBoolean
    /// 			# OPTIONAL
    /// 			password = $someString
    /// 		}
    /// 		# OPTIONAL
    /// 		restoreToDifferentContainer = $someString
    /// 		# OPTIONAL
    /// 		shouldContinueOnError = $someBoolean
    /// 		# OPTIONAL
    /// 		clearUpAttrsIfNullInBackup = $someBoolean
    /// 		# OPTIONAL
    /// 		credsForRestore = @{
    /// 			# REQUIRED
    /// 			password = $someString
    /// 			# REQUIRED
    /// 			username = $someString
    /// 		}
    /// 		# OPTIONAL
    /// 		alternateDcId = $someString
    /// 		# OPTIONAL
    /// 		objectMovedOptions = $someActiveDirectoryObjectMovedOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectMovedOption]) for enum values.
    /// 		# OPTIONAL
    /// 		shouldCreateMissingParents = $someBoolean
    /// 		# OPTIONAL
    /// 		containerRestoreOptions = @{
    /// 			# OPTIONAL
    /// 			shouldDeleteExtraObjects = $someBoolean
    /// 			# OPTIONAL
    /// 			shouldOnlyRecreateMissingObjects = $someBoolean
    /// 		}
    /// 		# OPTIONAL
    /// 		locationId = $someString
    /// 		# OPTIONAL
    /// 		hostId = $someString
    /// 		# OPTIONAL
    /// 		nameConflict = $someActiveDirectoryObjectNameConflictOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectNameConflictOption]) for enum values.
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
    /// Runs the RunForestRestoreFailedHealthChecks operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: RunForestRestoreFailedHealthChecks
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation RunForestRestoreFailedHealthChecks
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	taskchainUuid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RunActiveDirectoryForestRestoreFailedHealthChecksReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the StartSnapshotComparison operation
    /// of the 'Active Directory' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    ActiveDirectory
    /// # API Operation: StartSnapshotComparison
    /// 
    /// $query = New-RscMutationActiveDirectory -Operation StartSnapshotComparison
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	source = @{
    /// 		# OPTIONAL
    /// 		ref = @{
    /// 			# OPTIONAL
    /// 			snapshotId = $someString
    /// 			# OPTIONAL
    /// 			downloadConfig = @{
    /// 				# REQUIRED
    /// 				snapshotId = $someString
    /// 				# OPTIONAL
    /// 				downloadConfig = @{
    /// 					# OPTIONAL
    /// 					cloudRehydrationSpeed = $someCloudStorageRehydrationSpeed # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudStorageRehydrationSpeed]) for enum values.
    /// 					# OPTIONAL
    /// 					slaId = $someString
    /// 				}
    /// 				# REQUIRED
    /// 				locationId = $someString
    /// 			}
    /// 			# OPTIONAL
    /// 			odsConfig = @{
    /// 				# OPTIONAL
    /// 				slaId = $someString
    /// 			}
    /// 		}
    /// 	}
    /// 	# REQUIRED
    /// 	target = @{
    /// 		# OPTIONAL
    /// 		ref = @{
    /// 			# OPTIONAL
    /// 			snapshotId = $someString
    /// 			# OPTIONAL
    /// 			downloadConfig = @{
    /// 				# REQUIRED
    /// 				snapshotId = $someString
    /// 				# OPTIONAL
    /// 				downloadConfig = @{
    /// 					# OPTIONAL
    /// 					cloudRehydrationSpeed = $someCloudStorageRehydrationSpeed # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudStorageRehydrationSpeed]) for enum values.
    /// 					# OPTIONAL
    /// 					slaId = $someString
    /// 				}
    /// 				# REQUIRED
    /// 				locationId = $someString
    /// 			}
    /// 			# OPTIONAL
    /// 			odsConfig = @{
    /// 				# OPTIONAL
    /// 				slaId = $someString
    /// 			}
    /// 		}
    /// 	}
    /// 	# OPTIONAL
    /// 	whiteListAttribute = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	blackListAttribute = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: StartActiveDirectorySnapshotComparisonReply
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
        "RscMutationActiveDirectory",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscMutationActiveDirectory : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "AcknowledgeForestRestoreFailedHealthChecks",
                "CancelForestRestore",
                "CreateDownloadFilesJob",
                "CreateLiveMount",
                "CreateUnmount",
                "ModifyLiveMount",
                "RestoreForest",
                "RestoreForestV2",
                "RestoreObjects",
                "RunForestRestoreFailedHealthChecks",
                "StartSnapshotComparison",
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
                    case "AcknowledgeForestRestoreFailedHealthChecks":
                        this.ProcessRecord_AcknowledgeForestRestoreFailedHealthChecks();
                        break;
                    case "CancelForestRestore":
                        this.ProcessRecord_CancelForestRestore();
                        break;
                    case "CreateDownloadFilesJob":
                        this.ProcessRecord_CreateDownloadFilesJob();
                        break;
                    case "CreateLiveMount":
                        this.ProcessRecord_CreateLiveMount();
                        break;
                    case "CreateUnmount":
                        this.ProcessRecord_CreateUnmount();
                        break;
                    case "ModifyLiveMount":
                        this.ProcessRecord_ModifyLiveMount();
                        break;
                    case "RestoreForest":
                        this.ProcessRecord_RestoreForest();
                        break;
                    case "RestoreForestV2":
                        this.ProcessRecord_RestoreForestV2();
                        break;
                    case "RestoreObjects":
                        this.ProcessRecord_RestoreObjects();
                        break;
                    case "RunForestRestoreFailedHealthChecks":
                        this.ProcessRecord_RunForestRestoreFailedHealthChecks();
                        break;
                    case "StartSnapshotComparison":
                        this.ProcessRecord_StartSnapshotComparison();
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
        // acknowledgeActiveDirectoryForestRestoreFailedHealthChecks.
        internal void ProcessRecord_AcknowledgeForestRestoreFailedHealthChecks()
        {
            this._logger.name += " -AcknowledgeForestRestoreFailedHealthChecks";
            // Create new graphql operation acknowledgeActiveDirectoryForestRestoreFailedHealthChecks
            InitMutationAcknowledgeActiveDirectoryForestRestoreFailedHealthChecks();
        }

        // This parameter set invokes a single graphql operation:
        // cancelActiveDirectoryForestRestore.
        internal void ProcessRecord_CancelForestRestore()
        {
            this._logger.name += " -CancelForestRestore";
            // Create new graphql operation cancelActiveDirectoryForestRestore
            InitMutationCancelActiveDirectoryForestRestore();
        }

        // This parameter set invokes a single graphql operation:
        // createActiveDirectoryDownloadFilesJob.
        internal void ProcessRecord_CreateDownloadFilesJob()
        {
            this._logger.name += " -CreateDownloadFilesJob";
            // Create new graphql operation createActiveDirectoryDownloadFilesJob
            InitMutationCreateActiveDirectoryDownloadFilesJob();
        }

        // This parameter set invokes a single graphql operation:
        // createActiveDirectoryLiveMount.
        internal void ProcessRecord_CreateLiveMount()
        {
            this._logger.name += " -CreateLiveMount";
            // Create new graphql operation createActiveDirectoryLiveMount
            InitMutationCreateActiveDirectoryLiveMount();
        }

        // This parameter set invokes a single graphql operation:
        // createActiveDirectoryUnmount.
        internal void ProcessRecord_CreateUnmount()
        {
            this._logger.name += " -CreateUnmount";
            // Create new graphql operation createActiveDirectoryUnmount
            InitMutationCreateActiveDirectoryUnmount();
        }

        // This parameter set invokes a single graphql operation:
        // modifyActiveDirectoryLiveMount.
        internal void ProcessRecord_ModifyLiveMount()
        {
            this._logger.name += " -ModifyLiveMount";
            // Create new graphql operation modifyActiveDirectoryLiveMount
            InitMutationModifyActiveDirectoryLiveMount();
        }

        // This parameter set invokes a single graphql operation:
        // restoreActiveDirectoryForest.
        internal void ProcessRecord_RestoreForest()
        {
            this._logger.name += " -RestoreForest";
            // Create new graphql operation restoreActiveDirectoryForest
            InitMutationRestoreActiveDirectoryForest();
        }

        // This parameter set invokes a single graphql operation:
        // restoreActiveDirectoryForestV2.
        internal void ProcessRecord_RestoreForestV2()
        {
            this._logger.name += " -RestoreForestV2";
            // Create new graphql operation restoreActiveDirectoryForestV2
            InitMutationRestoreActiveDirectoryForestV2();
        }

        // This parameter set invokes a single graphql operation:
        // restoreActiveDirectoryObjects.
        internal void ProcessRecord_RestoreObjects()
        {
            this._logger.name += " -RestoreObjects";
            // Create new graphql operation restoreActiveDirectoryObjects
            InitMutationRestoreActiveDirectoryObjects();
        }

        // This parameter set invokes a single graphql operation:
        // runActiveDirectoryForestRestoreFailedHealthChecks.
        internal void ProcessRecord_RunForestRestoreFailedHealthChecks()
        {
            this._logger.name += " -RunForestRestoreFailedHealthChecks";
            // Create new graphql operation runActiveDirectoryForestRestoreFailedHealthChecks
            InitMutationRunActiveDirectoryForestRestoreFailedHealthChecks();
        }

        // This parameter set invokes a single graphql operation:
        // startActiveDirectorySnapshotComparison.
        internal void ProcessRecord_StartSnapshotComparison()
        {
            this._logger.name += " -StartSnapshotComparison";
            // Create new graphql operation startActiveDirectorySnapshotComparison
            InitMutationStartActiveDirectorySnapshotComparison();
        }


        // Create new GraphQL Mutation:
        // acknowledgeActiveDirectoryForestRestoreFailedHealthChecks(input: AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksInput!): AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply!
        internal void InitMutationAcknowledgeActiveDirectoryForestRestoreFailedHealthChecks()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationAcknowledgeActiveDirectoryForestRestoreFailedHealthChecks",
                "($input: AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksInput!)",
                "AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply",
                Mutation.AcknowledgeActiveDirectoryForestRestoreFailedHealthChecks,
                Mutation.AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	taskchainUuid = $someString
	# OPTIONAL
	promoteHosts = @(
		@{
			# REQUIRED
			hostId = $someString
			# OPTIONAL
			steps = @(
				$someForestRecoveryStep # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ForestRecoveryStep]) for enum values.
			)
		}
	)
	# OPTIONAL
	forestRestores = @(
		@{
			# REQUIRED
			dcId = $someString
			# OPTIONAL
			steps = @(
				$someForestRecoveryStep # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ForestRecoveryStep]) for enum values.
			)
		}
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // cancelActiveDirectoryForestRestore(input: StopJobInstanceInput!): StopJobInstanceReply!
        internal void InitMutationCancelActiveDirectoryForestRestore()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "StopJobInstanceInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCancelActiveDirectoryForestRestore",
                "($input: StopJobInstanceInput!)",
                "StopJobInstanceReply",
                Mutation.CancelActiveDirectoryForestRestore,
                Mutation.CancelActiveDirectoryForestRestoreFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	jobInstanceId = $someString
	# OPTIONAL
	eventSeriesId = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createActiveDirectoryDownloadFilesJob(input: CreateActiveDirectoryDownloadFilesJobInput!): AsyncRequestStatus!
        internal void InitMutationCreateActiveDirectoryDownloadFilesJob()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateActiveDirectoryDownloadFilesJobInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateActiveDirectoryDownloadFilesJob",
                "($input: CreateActiveDirectoryDownloadFilesJobInput!)",
                "AsyncRequestStatus",
                Mutation.CreateActiveDirectoryDownloadFilesJob,
                Mutation.CreateActiveDirectoryDownloadFilesJobFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		shouldUseStrongEncryption = $someBoolean
		# OPTIONAL
		zipPassword = $someString
		# REQUIRED
		paths = @(
			$someString
		)
		# OPTIONAL
		legalHoldDownloadConfig = @{
			# REQUIRED
			isLegalHoldDownload = $someBoolean
		}
	}
	# OPTIONAL
	userNote = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // createActiveDirectoryLiveMount(input: CreateActiveDirectoryLiveMountInput!): AsyncRequestStatus!
        internal void InitMutationCreateActiveDirectoryLiveMount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateActiveDirectoryLiveMountInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateActiveDirectoryLiveMount",
                "($input: CreateActiveDirectoryLiveMountInput!)",
                "AsyncRequestStatus",
                Mutation.CreateActiveDirectoryLiveMount,
                Mutation.CreateActiveDirectoryLiveMountFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		validUsers = @(
			$someString
		)
		# OPTIONAL
		validIps = @(
			$someString
		)
		# OPTIONAL
		mountExpiryInMinutes = $someInt
		# OPTIONAL
		domainControllerId = $someString
		# OPTIONAL
		password = $someString
		# OPTIONAL
		shouldBeWritable = $someBoolean
		# OPTIONAL
		domainName = $someString
		# OPTIONAL
		subnet = $someString
		# OPTIONAL
		shouldMountVhdx = $someBoolean
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // createActiveDirectoryUnmount(input: CreateActiveDirectoryUnmountInput!): AsyncRequestStatus!
        internal void InitMutationCreateActiveDirectoryUnmount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "CreateActiveDirectoryUnmountInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationCreateActiveDirectoryUnmount",
                "($input: CreateActiveDirectoryUnmountInput!)",
                "AsyncRequestStatus",
                Mutation.CreateActiveDirectoryUnmount,
                Mutation.CreateActiveDirectoryUnmountFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // modifyActiveDirectoryLiveMount(input: ModifyActiveDirectoryLiveMountInput!): Void
        internal void InitMutationModifyActiveDirectoryLiveMount()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ModifyActiveDirectoryLiveMountInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationModifyActiveDirectoryLiveMount",
                "($input: ModifyActiveDirectoryLiveMountInput!)",
                "System.String",
                Mutation.ModifyActiveDirectoryLiveMount,
                Mutation.ModifyActiveDirectoryLiveMountFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		validIps = @(
			$someString
		)
		# OPTIONAL
		password = $someString
		# OPTIONAL
		subnet = $someString
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreActiveDirectoryForest(input: RestoreActiveDirectoryForestInput!): CreateOnDemandJobReply!
        internal void InitMutationRestoreActiveDirectoryForest()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreActiveDirectoryForestInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreActiveDirectoryForest",
                "($input: RestoreActiveDirectoryForestInput!)",
                "CreateOnDemandJobReply",
                Mutation.RestoreActiveDirectoryForest,
                Mutation.RestoreActiveDirectoryForestFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	forestName = $someString
	# REQUIRED
	recoverJobConfigs = @(
		@{
			# OPTIONAL
			isRootDc = $someBoolean
			# REQUIRED
			cdmJobConfig = @{
				# OPTIONAL
				recoveryMethod = $someRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.RecoveryMethod]) for enum values.
				# OPTIONAL
				clientDnsRecoveryType = $someDnsRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DnsRecoveryType]) for enum values.
				# OPTIONAL
				shouldRebuildGc = $someBoolean
				# OPTIONAL
				dsrmAdminPassword = $someString
				# OPTIONAL
				dnsDelegationConfigs = @(
					@{
						# OPTIONAL
						nameserverStaticIp = $someString
						# REQUIRED
						nameserverFqdn = $someString
						# REQUIRED
						zoneName = $someString
						# REQUIRED
						nameserverIp = $someString
					}
				)
				# OPTIONAL
				clientDnsStaticIps = @(
					$someString
				)
				# REQUIRED
				snapshotId = $someString
				# OPTIONAL
				isBmr = $someBoolean
				# OPTIONAL
				shouldCleanupUnrecoveredDcMetadata = $someBoolean
				# OPTIONAL
				trustSecret = $someString
				# OPTIONAL
				winTimeServers = @(
					$someString
				)
				# OPTIONAL
				recoveredDcInfo = @(
					@{
						# REQUIRED
						fqdn = $someString
						# REQUIRED
						domainSid = $someString
						# REQUIRED
						dcIp = $someString
						# REQUIRED
						postRestoreHostIp = $someString
						# REQUIRED
						domainName = $someString
					}
				)
				# OPTIONAL
				clientDnsIps = @(
					$someString
				)
				# OPTIONAL
				networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
				# OPTIONAL
				dcsToCleanUp = @(
					$someString
				)
				# OPTIONAL
				fsmoRoles = @(
					$someDomainControllerOperationMasterRoles # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DomainControllerOperationMasterRoles]) for enum values.
				)
				# OPTIONAL
				password = $someString
				# OPTIONAL
				unRecoveredDcInfo = @(
					@{
						# REQUIRED
						fqdn = $someString
						# REQUIRED
						domainSid = $someString
						# REQUIRED
						domainName = $someString
					}
				)
				# OPTIONAL
				hostId = $someString
				# OPTIONAL
				shouldResetKerberos = $someBoolean
				# OPTIONAL
				username = $someString
			}
		}
	)
	# REQUIRED
	promoteJobConfigs = @(
		@{
			# REQUIRED
			domainId = $someString
			# REQUIRED
			cdmJobConfig = @{
				# REQUIRED
				dsrmModeAdminPassword = $someString
				# REQUIRED
				replicationSourceDcFqdn = $someString
				# OPTIONAL
				clientDnsStaticIps = @(
					$someString
				)
				# OPTIONAL
				snapshotId = $someString
				# OPTIONAL
				dcStaticIps = $someString
				# OPTIONAL
				dcIp = $someString
				# OPTIONAL
				clientDnsIps = @(
					$someString
				)
				# REQUIRED
				password = $someString
				# REQUIRED
				hostId = $someString
				# REQUIRED
				domainName = $someString
				# REQUIRED
				username = $someString
			}
		}
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreActiveDirectoryForestV2(input: RestoreActiveDirectoryForestV2Input!): RestoreActiveDirectoryForestV2Reply!
        internal void InitMutationRestoreActiveDirectoryForestV2()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreActiveDirectoryForestV2Input!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreActiveDirectoryForestV2",
                "($input: RestoreActiveDirectoryForestV2Input!)",
                "RestoreActiveDirectoryForestV2Reply",
                Mutation.RestoreActiveDirectoryForestV2,
                Mutation.RestoreActiveDirectoryForestV2FieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	forestConfig = @{
		# REQUIRED
		forestId = $someString
		# OPTIONAL
		dnsRecoveryType = $someDnsRecoveryType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DnsRecoveryType]) for enum values.
		# OPTIONAL
		customDnsIps = @(
			$someString
		)
		# OPTIONAL
		shouldRebuildGc = $someBoolean
		# OPTIONAL
		shouldResetKerberos = $someBoolean
		# OPTIONAL
		winTimeServers = @(
			$someString
		)
		# OPTIONAL
		recoveryPointInTime = $someDateTime
	}
	# REQUIRED
	domainConfigs = @(
		@{
			# REQUIRED
			domainSid = $someString
			# OPTIONAL
			username = $someString
			# OPTIONAL
			password = $someString
			# OPTIONAL
			dcConfigs = @(
				@{
					# REQUIRED
					snapshotId = $someString
					# OPTIONAL
					altHostId = $someString
					# OPTIONAL
					recoveryMethod = $someDcRecoveryMethod # Call [Enum]::GetValues([RubrikSecurityCloud.Types.DcRecoveryMethod]) for enum values.
					# OPTIONAL
					unselectedDcBehavior = $someUnselectedDcBehavior # Call [Enum]::GetValues([RubrikSecurityCloud.Types.UnselectedDcBehavior]) for enum values.
					# OPTIONAL
					networkInterfaceSetting = $someNetworkInterfaceSetting # Call [Enum]::GetValues([RubrikSecurityCloud.Types.NetworkInterfaceSetting]) for enum values.
					# OPTIONAL
					dsrmPassword = $someString
				}
			)
			# OPTIONAL
			hostPromotionConfigs = @(
				@{
					# REQUIRED
					hostId = $someString
					# OPTIONAL
					dsrmPassword = $someString
					# OPTIONAL
					ifmSnapshotId = $someString
				}
			)
		}
	)
	# OPTIONAL
	downloadConfigs = @(
		@{
			# REQUIRED
			snapshotId = $someString
			# REQUIRED
			archivalLocationId = $someString
			# REQUIRED
			slaId = $someString
		}
	)
}"
            );
        }

        // Create new GraphQL Mutation:
        // restoreActiveDirectoryObjects(input: RestoreActiveDirectoryObjectsInput!): AsyncRequestStatus!
        internal void InitMutationRestoreActiveDirectoryObjects()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RestoreActiveDirectoryObjectsInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRestoreActiveDirectoryObjects",
                "($input: RestoreActiveDirectoryObjectsInput!)",
                "AsyncRequestStatus",
                Mutation.RestoreActiveDirectoryObjects,
                Mutation.RestoreActiveDirectoryObjectsFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
	# REQUIRED
	config = @{
		# OPTIONAL
		shouldMergeLinkedAttrs = $someBoolean
		# REQUIRED
		domainControllerRecoveryObjects = @(
			@{
				# REQUIRED
				dnt = $someInt64
				# OPTIONAL
				objectType = $someActiveDirectoryObjectType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectType]) for enum values.
				# OPTIONAL
				attributes = @(
					$someString
				)
			}
		)
		# OPTIONAL
		userRestoreOptions = @{
			# OPTIONAL
			passwordOptions = $someActiveDirectoryUserPasswordRecoveryOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryUserPasswordRecoveryOption]) for enum values.
			# OPTIONAL
			shouldEnableUser = $someBoolean
			# OPTIONAL
			shouldChangePassword = $someBoolean
			# OPTIONAL
			password = $someString
		}
		# OPTIONAL
		restoreToDifferentContainer = $someString
		# OPTIONAL
		shouldContinueOnError = $someBoolean
		# OPTIONAL
		clearUpAttrsIfNullInBackup = $someBoolean
		# OPTIONAL
		credsForRestore = @{
			# REQUIRED
			password = $someString
			# REQUIRED
			username = $someString
		}
		# OPTIONAL
		alternateDcId = $someString
		# OPTIONAL
		objectMovedOptions = $someActiveDirectoryObjectMovedOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectMovedOption]) for enum values.
		# OPTIONAL
		shouldCreateMissingParents = $someBoolean
		# OPTIONAL
		containerRestoreOptions = @{
			# OPTIONAL
			shouldDeleteExtraObjects = $someBoolean
			# OPTIONAL
			shouldOnlyRecreateMissingObjects = $someBoolean
		}
		# OPTIONAL
		locationId = $someString
		# OPTIONAL
		hostId = $someString
		# OPTIONAL
		nameConflict = $someActiveDirectoryObjectNameConflictOption # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ActiveDirectoryObjectNameConflictOption]) for enum values.
	}
}"
            );
        }

        // Create new GraphQL Mutation:
        // runActiveDirectoryForestRestoreFailedHealthChecks(input: RunActiveDirectoryForestRestoreFailedHealthChecksInput!): RunActiveDirectoryForestRestoreFailedHealthChecksReply!
        internal void InitMutationRunActiveDirectoryForestRestoreFailedHealthChecks()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RunActiveDirectoryForestRestoreFailedHealthChecksInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationRunActiveDirectoryForestRestoreFailedHealthChecks",
                "($input: RunActiveDirectoryForestRestoreFailedHealthChecksInput!)",
                "RunActiveDirectoryForestRestoreFailedHealthChecksReply",
                Mutation.RunActiveDirectoryForestRestoreFailedHealthChecks,
                Mutation.RunActiveDirectoryForestRestoreFailedHealthChecksFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	taskchainUuid = $someString
}"
            );
        }

        // Create new GraphQL Mutation:
        // startActiveDirectorySnapshotComparison(input: StartActiveDirectorySnapshotComparisonInput!): StartActiveDirectorySnapshotComparisonReply!
        internal void InitMutationStartActiveDirectorySnapshotComparison()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "StartActiveDirectorySnapshotComparisonInput!"),
            };
            Initialize(
                argDefs,
                "mutation",
                "MutationStartActiveDirectorySnapshotComparison",
                "($input: StartActiveDirectorySnapshotComparisonInput!)",
                "StartActiveDirectorySnapshotComparisonReply",
                Mutation.StartActiveDirectorySnapshotComparison,
                Mutation.StartActiveDirectorySnapshotComparisonFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	source = @{
		# OPTIONAL
		ref = @{
			# OPTIONAL
			snapshotId = $someString
			# OPTIONAL
			downloadConfig = @{
				# REQUIRED
				snapshotId = $someString
				# OPTIONAL
				downloadConfig = @{
					# OPTIONAL
					cloudRehydrationSpeed = $someCloudStorageRehydrationSpeed # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudStorageRehydrationSpeed]) for enum values.
					# OPTIONAL
					slaId = $someString
				}
				# REQUIRED
				locationId = $someString
			}
			# OPTIONAL
			odsConfig = @{
				# OPTIONAL
				slaId = $someString
			}
		}
	}
	# REQUIRED
	target = @{
		# OPTIONAL
		ref = @{
			# OPTIONAL
			snapshotId = $someString
			# OPTIONAL
			downloadConfig = @{
				# REQUIRED
				snapshotId = $someString
				# OPTIONAL
				downloadConfig = @{
					# OPTIONAL
					cloudRehydrationSpeed = $someCloudStorageRehydrationSpeed # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CloudStorageRehydrationSpeed]) for enum values.
					# OPTIONAL
					slaId = $someString
				}
				# REQUIRED
				locationId = $someString
			}
			# OPTIONAL
			odsConfig = @{
				# OPTIONAL
				slaId = $someString
			}
		}
	}
	# OPTIONAL
	whiteListAttribute = @(
		$someString
	)
	# OPTIONAL
	blackListAttribute = @(
		$someString
	)
}"
            );
        }


    } // class New_RscMutationActiveDirectory
}